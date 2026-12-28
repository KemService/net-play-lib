namespace NetPlayLib.GameMatchMaking.Team;

public sealed record TeamInvite(string InviteCode) : MatchmakingEvent
{
    public override string ToString() => nameof(TeamInvite);
}

public sealed record TeamLeft(string? Reason) : MatchmakingEvent;
