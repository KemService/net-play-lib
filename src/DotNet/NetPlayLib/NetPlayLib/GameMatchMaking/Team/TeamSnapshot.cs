namespace NetPlayLib.GameMatchMaking.Team;

public sealed record TeamSnapshot(string GameId, string Mode, string Region, string State, IReadOnlyList<TeamMember> Members,
    int YouIndex, int LeaderIndex, bool Searching, bool InMatch, string ReadyId, long ReadyDeadline,
    long ExpiresAt, long ReturnBy, string? InviteCode, string? StartError) : MatchmakingEvent
{
    public override string ToString() => nameof(TeamSnapshot);
}
