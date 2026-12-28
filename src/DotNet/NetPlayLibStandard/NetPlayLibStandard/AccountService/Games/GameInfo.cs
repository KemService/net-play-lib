namespace NetPlayLib.AccountService.Games;

/// <summary>
/// A game known to the Account Service.
/// </summary>
/// <param name="Code">The game code.</param>
/// <param name="Name">The display name.</param>
public sealed record GameInfo(string Code, string Name);
