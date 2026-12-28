namespace NetPlayLib.AccountService.Bans;

/// <summary>A ban of the whole account. A null <see cref="ExpiresAt"/> means permanent.</summary>
public sealed record AccountBan(string Reason, DateTimeOffset? ExpiresAt);

/// <summary>A ban from one game. A null <see cref="ExpiresAt"/> means permanent.</summary>
public sealed record GameBan(string GameCode, string Name, string Reason, DateTimeOffset? ExpiresAt);

public sealed record BanList(AccountBan? Account, IReadOnlyList<GameBan> Games);

/// <summary><see cref="Scope"/> is "account" or "game". A null <see cref="ExpiresAt"/> means permanent.</summary>
public sealed record BanDetail(string Scope, string Reason, DateTimeOffset? ExpiresAt);

public sealed record BanStatus(bool Banned, BanDetail? Ban);
