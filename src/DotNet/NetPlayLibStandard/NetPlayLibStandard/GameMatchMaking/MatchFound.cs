namespace NetPlayLib.GameMatchMaking;

public sealed record MatchFound(string? TicketId, string? CustomMatchId, string MatchId, string GameCode, string Mode, string Region,
    string ServerId, string ServerHost, int ServerPort, int Team, string JoinToken, long? ExpiresAt,
    IReadOnlyList<MatchPlayer> Players) : MatchmakingEvent
{
    #region Methods

    public override string ToString() => nameof(MatchFound);

    #endregion
}

public sealed record MatchPlayer(string UserId, int Team, bool IsBot);
