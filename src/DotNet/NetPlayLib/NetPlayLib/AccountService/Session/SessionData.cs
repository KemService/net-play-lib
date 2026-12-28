namespace NetPlayLib.AccountService.Session;

/// <summary>
/// The data an <see cref="ISessionStore"/> saves. The tokens are secrets; do not log them.
/// </summary>
/// <param name="AccountServiceUrl">The Account Service that issued the tokens.</param>
/// <param name="AccessToken">The access token, or null after sign-out.</param>
/// <param name="RefreshToken">The refresh token, or null after sign-out.</param>
/// <param name="AccessTokenExpiresAt">When the access token expires.</param>
/// <param name="GuestToken">The guest credential, or null for a regular account.</param>
public sealed record SessionData(
    Uri AccountServiceUrl,
    string? AccessToken,
    string? RefreshToken,
    DateTimeOffset AccessTokenExpiresAt,
    string? GuestToken = null)
{
    #region Methods

    /// <summary>
    /// Returns the type name only, so that no secret reaches a log.
    /// </summary>
    public override string ToString() => nameof(SessionData);

    #endregion
}

