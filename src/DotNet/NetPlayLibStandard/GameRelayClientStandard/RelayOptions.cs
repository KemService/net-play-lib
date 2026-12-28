namespace NetPlayLib.GameRelay;

/// <summary>
/// Settings of a relay connection. Invalid values are reported when joining.
/// </summary>
public sealed class RelayOptions
{
    #region Fields

    /// <summary>
    /// Selects the transport by scheme: <c>ws://host:7780/ws</c> or <c>wss</c>, <c>tcp://host:7777</c>
    /// or <c>tcps</c> (behind a TLS proxy), and <c>kcp://host:7779</c>. TCP and KCP are not encrypted.
    /// </summary>
    public Uri Endpoint { get; }

    /// <summary>Limit for connecting and for each command.</summary>
    public TimeSpan RequestTimeout { get; init; } = TimeSpan.FromSeconds(10);

    /// <summary>
    /// How often the connection is kept alive.
    /// </summary>
    public TimeSpan KeepAliveInterval { get; init; } = TimeSpan.FromSeconds(10);

    /// <summary>
    /// The connection is dropped when a keepalive stays unanswered this long. TCP and KCP drop it when nothing
    /// arrives for <see cref="KeepAliveInterval"/> plus this time, which must exceed the server's 15 seconds.
    /// </summary>
    public TimeSpan KeepAliveTimeout { get; init; } = TimeSpan.FromSeconds(20);

    /// <summary>Use <c>max_packet_size_bytes</c> from <c>GET /api/protocols</c>.</summary>
    public int MaxPacketSizeBytes { get; init; } = 65536;

    /// <summary>Events waiting to be read. The connection is closed when the reader falls further behind.</summary>
    public int EventCapacity { get; init; } = 1024;

    #endregion

    #region Constructors

    /// <summary>
    /// Creates options for a relay.
    /// </summary>
    /// <param name="endpoint">The server URL. See <see cref="Endpoint"/>.</param>
    public RelayOptions(Uri endpoint)
    {
        Endpoint = endpoint;
    }

    #endregion
}
