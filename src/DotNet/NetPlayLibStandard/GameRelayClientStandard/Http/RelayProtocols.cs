namespace NetPlayLib.GameRelay.Http;

/// <summary>
/// A transport the relay accepts.
/// </summary>
/// <param name="Name"><c>ws</c>, <c>tcp</c> or <c>kcp</c>.</param>
/// <param name="Path">The URL path, for WebSocket.</param>
/// <param name="Port">The port.</param>
/// <param name="Secure">Whether TLS is used.</param>
/// <param name="Subprotocol">The protocol version.</param>
public sealed record RelayTransport(string Name, string? Path, int Port, bool Secure, string Subprotocol);

/// <summary>
/// The transports that accept connections right now.
/// </summary>
/// <param name="DirectRoomsEnabled">Whether Direct rooms can be created.</param>
/// <param name="MatchmakingEnabled">Whether Matchmaking rooms are served.</param>
/// <param name="MaxPacketSizeBytes">Use it for <see cref="RelayOptions.MaxPacketSizeBytes"/>.</param>
/// <param name="Protocols">The transports.</param>
public sealed record RelayProtocols(bool DirectRoomsEnabled, bool MatchmakingEnabled, int MaxPacketSizeBytes,
    IReadOnlyList<RelayTransport> Protocols)
{
    #region Methods

    // The server reports no host name, so the caller passes the one it called.

    /// <summary>The WebSocket endpoint, or <c>null</c> when WebSocket is not accepting connections.</summary>
    public Uri? GetWebSocketEndpoint(string host) => GetEndpoint("ws", "ws", "wss", host);

    /// <summary>The TCP endpoint, or <c>null</c> when TCP is not accepting connections.</summary>
    public Uri? GetTcpEndpoint(string host) => GetEndpoint("tcp", "tcp", "tcps", host);

    /// <summary>The KCP endpoint, or <c>null</c> when KCP is not accepting connections.</summary>
    public Uri? GetKcpEndpoint(string host) => GetEndpoint("kcp", "kcp", "kcp", host);

    private Uri? GetEndpoint(string name, string scheme, string secureScheme, string host)
    {
        if (string.IsNullOrEmpty(host))
            throw new ArgumentException("A non-empty value is required.", nameof(host));
        var transport = Protocols.FirstOrDefault(item => item.Name == name && item.Subprotocol == "relay.v1");
        return transport is null
            ? null
            : new UriBuilder(transport.Secure ? secureScheme : scheme, host, transport.Port,
                name == "ws" ? transport.Path ?? "/ws" : "").Uri;
    }

    #endregion
}
