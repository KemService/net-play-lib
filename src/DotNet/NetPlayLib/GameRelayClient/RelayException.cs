namespace NetPlayLib.GameRelay;

/// <summary>
/// The server rejected a command or an HTTP request. Match on <see cref="ErrorCode"/>.
/// </summary>
public sealed class RelayException : Exception
{
    #region Fields

    /// <summary>The command name, or <c>null</c> for an HTTP request.</summary>
    public string? Action { get; }

    /// <summary>
    /// The server's <c>error_code</c>.
    /// </summary>
    public string? ErrorCode { get; }

    #endregion

    #region Constructors

    internal RelayException(string? action, string? errorCode, string? errorMessage)
        : base(errorMessage ?? "The relay rejected the request.")
    {
        Action = action;
        ErrorCode = errorCode;
    }

    #endregion
}
