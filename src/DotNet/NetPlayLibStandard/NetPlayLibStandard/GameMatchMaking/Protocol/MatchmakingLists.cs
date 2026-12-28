namespace NetPlayLib.GameMatchMaking.Protocol;

internal sealed record MatchmakingGameList(IReadOnlyList<MatchmakingGame> Items);

internal sealed record MatchmakingModeList(string GameCode, IReadOnlyList<MatchmakingMode> Items);
