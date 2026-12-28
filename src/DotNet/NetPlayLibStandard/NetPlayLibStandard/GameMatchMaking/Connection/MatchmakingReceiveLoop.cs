using System.Net.WebSockets;
using Newtonsoft.Json.Linq;
using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Connection;

internal sealed partial class MatchmakingConnection
{
    #region Receiving

    private async Task ReceiveAsync()
    {
        var buffer = new byte[4096];
        using var message = new MemoryStream();
        try
        {
            while (true)
            {
                var part = await socket.ReceiveAsync(buffer.AsMemory(), lifetime.Token).ConfigureAwait(false);
                // Anything from the server, not only PONG, shows that the connection is alive.
                Interlocked.Exchange(ref unansweredPings, 0);
                if (part.MessageType == WebSocketMessageType.Close)
                    throw new IOException($"Matchmaking closed the connection ({socket.CloseStatus}).");
                if (part.MessageType != WebSocketMessageType.Binary
                    || message.Length + part.Count > options.MaxIncomingMessageBytes)
                    throw new InvalidDataException("Invalid matchmaking WebSocket message.");

                message.Write(buffer, 0, part.Count);
                if (!part.EndOfMessage)
                    continue;

                HandleFrame(message.GetBuffer().AsMemory(0, (int)message.Length));
                message.SetLength(0);
            }
        }
        catch (Exception error)
        {
            Stop(error);
        }
    }

    private void HandleFrame(ReadOnlyMemory<byte> frame)
    {
        var bytes = frame.Span;
        if (bytes.Length < MatchmakingFrameCodec.HeaderSize || bytes[1] != 0 || bytes[2] != 0)
            throw new InvalidDataException("Invalid matchmaking frame header.");

        var opcode = (MatchmakingOpcode)bytes[0];
        var payload = frame[MatchmakingFrameCodec.HeaderSize..];
        if (opcode == MatchmakingOpcode.Pong)
        {
            if (payload.Length != 8)
                throw new InvalidDataException("Invalid matchmaking pong.");
            return;
        }

        var json = StrictJson.Parse(payload);
        if (opcode == MatchmakingOpcode.Response)
        {
            HandleResponse(MatchmakingFrameCodec.Read<MatchmakingResponse>(json));
            return;
        }

        var data = (json as JObject)?["data"]
            ?? throw new InvalidDataException("A matchmaking event has no data.");
        Publish(MatchmakingEventRouter.Read(opcode, data));
    }

    private void HandleResponse(MatchmakingResponse response)
    {
        if (response.RequestId is not { } requestId)
        {
            if (response.Success)
                throw new InvalidDataException("A matchmaking response has no request ID.");

            Publish(new MatchmakingProtocolError(response.Action, response.ErrorCode, response.ErrorMessage));
            return;
        }

        if (!requests.TryGetValue(requestId, out var pending))
            return;

        if (response.Success)
            pending.TrySetResult(response.Data);
        else
            pending.TrySetException(new MatchmakingException(response.Action, response.ErrorCode, response.ErrorMessage));
    }

    #endregion

    #region Events

    private void Publish(MatchmakingEvent message)
    {
        if (!events.Writer.TryWrite(message) && Volatile.Read(ref stopped) == 0)
            throw new IOException("The matchmaking event reader is not keeping up.");
    }

    #endregion
}
