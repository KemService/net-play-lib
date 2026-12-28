namespace NetPlayLib.GameMatchMaking.Team;

public sealed record TeamInvite(string InviteCode) : MatchmakingEvent
{
    #region Methods

    public override string ToString() => nameof(TeamInvite);

    #endregion
}

public sealed record TeamLeft(string? Reason) : MatchmakingEvent;
