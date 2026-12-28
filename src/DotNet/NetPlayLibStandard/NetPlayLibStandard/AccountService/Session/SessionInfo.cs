namespace NetPlayLib.AccountService.Session;

/// <summary>
/// One sign-in session of the account.
/// </summary>
/// <param name="Id">Pass it to <see cref="SessionClient.RevokeAsync"/>.</param>
/// <param name="Ip">The address the session was used from.</param>
/// <param name="UserAgent">The client that signed in.</param>
/// <param name="CreatedAt">When the session was created.</param>
/// <param name="LastUsedAt">When it was last used.</param>
/// <param name="ExpiresAt">When it expires.</param>
/// <param name="Current">Whether it is the session making this request.</param>
public sealed record SessionInfo(
    Guid Id,
    string Ip,
    string UserAgent,
    DateTimeOffset CreatedAt,
    DateTimeOffset LastUsedAt,
    DateTimeOffset ExpiresAt,
    bool Current);
