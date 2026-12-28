namespace NetPlayLib.GameMatchMaking;

/// <summary>
/// Settings of a Matchmaking connection. Invalid values are reported when connecting.
/// </summary>
public sealed class MatchmakingOptions
{
    #region Fields

    /// <summary>
    /// The ws or wss URL of the server.
    /// </summary>
    public Uri Endpoint { get; }
    /// <summary>
    /// How often the connection is pinged.
    /// </summary>
    public TimeSpan HeartbeatInterval { get; init; } = TimeSpan.FromSeconds(10);
    /// <summary>
    /// Time limit for each command.
    /// </summary>
    public TimeSpan RequestTimeout { get; init; } = TimeSpan.FromSeconds(15);
    /// <summary>
    /// Largest message accepted from the server.
    /// </summary>
    public int MaxIncomingMessageBytes { get; init; } = 1024 * 1024;

    #endregion

    #region Constructors

    /// <summary>
    /// Creates options for a server.
    /// </summary>
    /// <param name="endpoint">Absolute ws or wss URL of the server.</param>
    public MatchmakingOptions(Uri endpoint)
    {
        Endpoint = endpoint;
    }

    #endregion
}
