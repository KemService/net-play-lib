namespace NetPlayLib.GameMatchMaking;

/// <summary>
/// A game that is enabled in Matchmaking.
/// </summary>
/// <param name="GameCode">The game code.</param>
/// <param name="Name">The display name.</param>
public sealed record MatchmakingGame(string GameCode, string Name);
