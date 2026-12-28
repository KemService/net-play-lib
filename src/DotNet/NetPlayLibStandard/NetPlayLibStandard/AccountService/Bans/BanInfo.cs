namespace NetPlayLib.AccountService.Bans;

/// <summary>
/// A ban of the whole account.
/// </summary>
/// <param name="Reason">Why the account is banned.</param>
/// <param name="ExpiresAt">When the ban ends, or null when it does not expire.</param>
public sealed record AccountBan(string Reason, DateTimeOffset? ExpiresAt);

/// <summary>
/// A ban from one game.
/// </summary>
/// <param name="GameCode">The game.</param>
/// <param name="Name">The game's display name.</param>
/// <param name="Reason">Why the account is banned.</param>
/// <param name="ExpiresAt">When the ban ends, or null when it does not expire.</param>
public sealed record GameBan(string GameCode, string Name, string Reason, DateTimeOffset? ExpiresAt);

/// <summary>
/// The bans of an account.
/// </summary>
/// <param name="Account">The account ban, or null when there is none.</param>
/// <param name="Games">The game bans.</param>
public sealed record BanList(AccountBan? Account, IReadOnlyList<GameBan> Games);

/// <summary>
/// The ban that a status check found.
/// </summary>
/// <param name="Scope">Whether the ban covers the account or a game, as named by the server.</param>
/// <param name="Reason">Why the account is banned.</param>
/// <param name="ExpiresAt">When the ban ends, or null when it does not expire.</param>
public sealed record BanDetail(string Scope, string Reason, DateTimeOffset? ExpiresAt);

/// <summary>
/// The answer of a ban check.
/// </summary>
/// <param name="Banned">Whether the account is banned.</param>
/// <param name="Ban">The ban, or null when not banned.</param>
public sealed record BanStatus(bool Banned, BanDetail? Ban);
