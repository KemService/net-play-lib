using System.Buffers.Binary;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NetPlayLib.GameRelay.Events;
using NetPlayLib.GameRelay.Protocol;
using NetPlayLib.GameRelay.Room;
using NetPlayLib.GameRelay.Transport;
using NetPlayLib.Utils;

namespace NetPlayLib.GameRelay.Connection;

internal sealed partial class RelayConnection
{
    #region Fields

    private static readonly TimeSpan CloseReportWait = TimeSpan.FromSeconds(1);
    private const uint AdmissionRequestId = 1;

    private bool roomGone;

    #endregion

    #region Receiving

    private async Task ReceiveAsync()
    {
        try
        {
            while (true)
            {
                TransportMessage message;
                try
                {
                    message = await transport.ReceiveAsync(lifetime.Token).ConfigureAwait(false);
                }
                // Invalid data is a protocol violation; everything else means the connection is gone.
                catch (Exception error) when (error is not InvalidDataException)
                {
                    Stop(closing ? null : Lost(error));
                    return;
                }

                if (message.IsClose)
                {
                    Stop(closing ? null : Closed(message.CloseCode));
                    return;
                }

                Interlocked.Increment(ref received);
                HandleFrame(message.Frame);
            }
        }
        catch (Exception error)
        {
            Stop(closing ? null : error);
        }
    }

    private void HandleFrame(ReadOnlyMemory<byte> frame)
    {
        if (frame.Length < RelayFrameCodec.HeaderSize)
            throw new InvalidDataException("Invalid relay frame header.");

        var opcode = (RelayOpcode)frame.Span[0];
        var peerId = BinaryPrimitives.ReadUInt16BigEndian(frame.Span[1..]);
        var payload = frame[RelayFrameCodec.HeaderSize..];

        if (opcode is >= RelayOpcode.RelayToMaster and <= RelayOpcode.RelayPeerPrivate)
        {
            // The receive buffer is reused, so the payload is copied.
            Publish(new GameMessage(peerId, (GameMessageKind)opcode, payload.ToArray()));
            return;
        }

        if (opcode == RelayOpcode.Pong)
        {
            if (payload.Length != sizeof(ulong))
                throw new InvalidDataException("Invalid relay pong.");
            if (pings.TryGetValue(BinaryPrimitives.ReadUInt64BigEndian(payload.Span), out var pong))
                pong.TrySetResult(true);
            return;
        }

        JToken json;
        try
        {
            json = StrictJson.Parse(payload);
        }
        catch (JsonException)
        {
            // Events added by a newer server are ignored, whatever their format.
            if (!Enum.IsDefined(typeof(RelayOpcode), opcode))
                return;
            throw new InvalidDataException("A relay payload is not valid JSON.");
        }

        if (opcode == RelayOpcode.Response)
        {
            HandleResponse(RelayJson.Read<RelayResponse>(json));
            return;
        }

        if (json is not JObject root || !root.TryGetValue("data", out var data))
        {
            if (!Enum.IsDefined(typeof(RelayOpcode), opcode))
                return;
            throw new InvalidDataException("A relay event has no data.");
        }

        HandleEvent(RelayEventRouter.Read(opcode, data!));
    }

    private void HandleResponse(RelayResponse response)
    {
        if (response.RequestId is not { } requestId)
        {
            if (response.Success)
                throw new InvalidDataException("A relay response has no request ID.");

            Publish(new RelayProtocolError(response.Action, response.ErrorCode, response.ErrorMessage));
            return;
        }

        if (!requests.TryGetValue(requestId, out var pending))
            return;

        if (!response.Success)
        {
            pending.TrySetException(new RelayException(response.Action, response.ErrorCode, response.ErrorMessage));
            return;
        }

        // Stored here, not by the caller, so that the events that follow apply to it.
        if (requestId == AdmissionRequestId)
        {
            var snapshot = response.Data
                ?? throw new InvalidDataException("The join response has no room snapshot.");
            Volatile.Write(ref state, RelayJson.Read<RoomState>(snapshot));
        }

        pending.TrySetResult(response.Data);
    }

    private RelayClosedException Closed(int? closeCode) =>
        new(closeCode, !roomGone && closeCode is not (RelayCloseCode.Normal or RelayCloseCode.GoingAway
            or RelayCloseCode.Kicked));

    private RelayClosedException Lost(Exception error) => new(null, !roomGone, error);

    #endregion

    #region Events

    private void HandleEvent(RelayEvent message)
    {
        var current = Volatile.Read(ref state)
            ?? throw new InvalidDataException("A relay event arrived before the room snapshot.");
        Volatile.Write(ref state, RoomStateReducer.Apply(current, message));
        roomGone |= message is Kicked or RoomClosed;
        Publish(message);
    }

    private void Publish(RelayEvent message)
    {
        if (!events.Writer.TryWrite(message) && Volatile.Read(ref stopped) == 0)
            throw new IOException("The relay event reader is not keeping up.");
    }

    #endregion
}
