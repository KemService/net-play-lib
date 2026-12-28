namespace NetPlayLib.AccountService.Games;

/// <summary>
/// A game that the account has saved data for.
/// </summary>
/// <param name="Code">The game code.</param>
/// <param name="Name">The display name.</param>
/// <param name="Active">Whether the game is currently active.</param>
/// <param name="LastSavedAt">When data was last saved.</param>
public sealed record PlayedGame(string Code, string Name, bool Active, DateTimeOffset LastSavedAt);
