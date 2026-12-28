namespace NetPlayLib.GameMatchMaking;

public sealed class MatchmakingOptions
{
    #region Fields

    public Uri Endpoint { get; }
    public TimeSpan HeartbeatInterval { get; init; } = TimeSpan.FromSeconds(10);
    public TimeSpan RequestTimeout { get; init; } = TimeSpan.FromSeconds(15);
    public int MaxIncomingMessageBytes { get; init; } = 1024 * 1024;

    #endregion

    #region Constructors

    public MatchmakingOptions(Uri endpoint)
    {
        Endpoint = endpoint;
    }

    #endregion
}
