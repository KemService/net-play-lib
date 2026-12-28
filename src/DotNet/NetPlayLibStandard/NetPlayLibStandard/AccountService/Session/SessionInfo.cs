namespace NetPlayLib.AccountService.Session;

public sealed record SessionInfo(
    Guid Id,
    string Ip,
    string UserAgent,
    DateTimeOffset CreatedAt,
    DateTimeOffset LastUsedAt,
    DateTimeOffset ExpiresAt,
    bool Current);
