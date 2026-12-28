using System.Net.WebSockets;

namespace NetPlayLib.GameRelay.Transport;

internal sealed class WebSocketTransport : RelayTransport
{
    #region Fields

    private const string SubProtocol = "relay.v1";

    private readonly RelayOptions options;
    private readonly ClientWebSocket socket = new();
    private readonly byte[] buffer = new byte[4096];
    private readonly MemoryStream message = new();

    // netstandard2.1 has no ClientWebSocketOptions.KeepAliveTimeout.
    internal override bool NeedsPingKeepAlive => true;

    #endregion

    #region Constructors

    internal WebSocketTransport(RelayOptions options)
    {
        this.options = options;
        socket.Options.AddSubProtocol(SubProtocol);
        socket.Options.KeepAliveInterval = options.KeepAliveInterval;
    }

    #endregion

    #region Operations

    internal override async Task ConnectAsync(CancellationToken cancellationToken)
    {
        await socket.ConnectAsync(options.Endpoint, cancellationToken).ConfigureAwait(false);
        if (socket.SubProtocol != SubProtocol)
            throw new InvalidDataException($"The server did not negotiate {SubProtocol}.");
    }

    internal override Task SendAsync(byte[] frame, CancellationToken cancellationToken) =>
        socket.SendAsync(frame.AsMemory(), WebSocketMessageType.Binary, true, cancellationToken).AsTask();

    internal override async Task<TransportMessage> ReceiveAsync(CancellationToken cancellationToken)
    {
        message.SetLength(0);
        while (true)
        {
            var part = await socket.ReceiveAsync(buffer.AsMemory(), cancellationToken).ConfigureAwait(false);
            if (part.MessageType == WebSocketMessageType.Close)
                return TransportMessage.Closed((int?)socket.CloseStatus);

            if (part.MessageType != WebSocketMessageType.Binary
                || message.Length + part.Count > options.MaxPacketSizeBytes)
                throw new InvalidDataException("Invalid relay WebSocket message.");

            message.Write(buffer, 0, part.Count);
            if (part.EndOfMessage)
                return TransportMessage.Data(message.GetBuffer().AsMemory(0, (int)message.Length));
        }
    }

    internal override Task CloseAsync(ushort code, CancellationToken cancellationToken) =>
        socket.CloseOutputAsync((WebSocketCloseStatus)code, null, cancellationToken);

    internal override void Abort() => socket.Abort();

    public override void Dispose()
    {
        socket.Dispose();
        message.Dispose();
    }

    #endregion
}
