namespace NetPlayLib.AccountService.Games;

public sealed record PlayedGame(string Code, string Name, bool Active, DateTimeOffset LastSavedAt);
