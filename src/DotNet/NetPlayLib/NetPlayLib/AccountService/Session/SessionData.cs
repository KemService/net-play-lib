namespace NetPlayLib.AccountService.Session;

/// <summary>A saved account session. Treat all tokens as credentials.</summary>
public sealed record SessionData(
    Uri AccountServiceUrl,
    string? AccessToken,
    string? RefreshToken,
    DateTimeOffset AccessTokenExpiresAt,
    string? GuestToken = null)
{
    #region Methods

    public override string ToString() => nameof(SessionData);

    #endregion
}

