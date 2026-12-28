namespace NetPlayLib.GameMatchMaking;

public sealed class MatchmakingException : Exception
{
    internal MatchmakingException(string? action, string? errorCode, string? errorMessage)
        : base(errorMessage ?? "Matchmaking rejected the request.")
    {
        Action = action;
        ErrorCode = errorCode;
    }

    public string? Action { get; }
    public string? ErrorCode { get; }
}
