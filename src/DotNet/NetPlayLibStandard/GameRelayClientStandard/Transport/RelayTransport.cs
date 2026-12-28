namespace NetPlayLib.GameRelay.Transport;

/// <summary>Carries whole relay frames. The connection serializes calls to <see cref="SendAsync"/>.</summary>
internal abstract class RelayTransport : IDisposable
{
    #region Fields

    /// <summary>Whether a close is only complete once the receive side ends.</summary>
    internal virtual bool WaitsForPeerClose => true;

    /// <summary>Whether the connection has to send its own pings to notice a dead server.</summary>
    internal virtual bool NeedsPingKeepAlive => false;

    #endregion

    #region Constructors

    internal static RelayTransport Create(RelayOptions options) =>
        options.Endpoint switch
        {
            { IsAbsoluteUri: true, Scheme: "ws" or "wss" } => new WebSocketTransport(options),
            { IsAbsoluteUri: true, Scheme: "tcp" or "tcps", Port: > 0 } => new TcpTransport(options),
            { IsAbsoluteUri: true, Scheme: "kcp", Port: > 0 } => new KcpTransport(options),
            _ => throw new ArgumentException(
                "An absolute ws, wss, tcp, tcps or kcp endpoint is required.", nameof(options))
        };

    #endregion

    #region Operations

    internal abstract Task ConnectAsync(CancellationToken cancellationToken);

    /// <summary>Canceling a send can leave the transport unusable.</summary>
    internal abstract Task SendAsync(byte[] frame, CancellationToken cancellationToken);

    /// <summary>The next frame or close. The frame is only valid until the next call.</summary>
    internal abstract Task<TransportMessage> ReceiveAsync(CancellationToken cancellationToken);

    /// <summary>Tells the server that the client is closing with <paramref name="code"/>.</summary>
    internal abstract Task CloseAsync(ushort code, CancellationToken cancellationToken);

    /// <summary>Drops the connection at once. Safe to call while other operations run.</summary>
    internal abstract void Abort();

    public abstract void Dispose();

    #endregion
}

internal readonly record struct TransportMessage(ReadOnlyMemory<byte> Frame, bool IsClose, int? CloseCode)
{
    #region Factories

    internal static TransportMessage Data(ReadOnlyMemory<byte> frame) => new(frame, false, null);

    internal static TransportMessage Closed(int? code) => new(default, true, code);

    #endregion
}
