namespace NetPlayLib.GameMatchMaking;

public sealed class MatchmakingOptions(Uri endpoint)
{
    public Uri Endpoint { get; } = endpoint;
    public TimeSpan HeartbeatInterval { get; init; } = TimeSpan.FromSeconds(10);
    public TimeSpan RequestTimeout { get; init; } = TimeSpan.FromSeconds(15);
    public int MaxIncomingMessageBytes { get; init; } = 1024 * 1024;
}
