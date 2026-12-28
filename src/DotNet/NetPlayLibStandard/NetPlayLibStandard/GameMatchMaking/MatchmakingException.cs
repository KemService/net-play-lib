namespace NetPlayLib.GameMatchMaking;

/// <summary>
/// Matchmaking rejected a command. Match on <see cref="ErrorCode"/>.
/// </summary>
public sealed class MatchmakingException : Exception
{
    #region Fields

    /// <summary>
    /// The command name.
    /// </summary>
    public string? Action { get; }
    /// <summary>
    /// The server's <c>error_code</c>.
    /// </summary>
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
