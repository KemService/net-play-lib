namespace NetPlayLib.GameMatchMaking;

public sealed class MatchmakingException : Exception
{
    #region Fields

    public string? Action { get; }
    public string? ErrorCode { get; }

    #endregion

    #region Constructors

    internal MatchmakingException(string? action, string? errorCode, string? errorMessage)
        : base(errorMessage ?? "Matchmaking rejected the request.")
    {
        Action = action;
        ErrorCode = errorCode;
    }

    #endregion
}
