namespace NetPlayLib.GameMatchMaking;

public sealed record MatchFound(string? TicketId, string? CustomMatchId, string MatchId, string GameId, string Mode, string Region,
    string ServerId, string ServerHost, int ServerPort, int Team, string JoinToken, long? ExpiresAt,
    IReadOnlyList<MatchPlayer> Players) : MatchmakingEvent
{
    public override string ToString() => nameof(MatchFound);
}

public sealed record MatchPlayer(string UserId, int Team, bool IsBot);
