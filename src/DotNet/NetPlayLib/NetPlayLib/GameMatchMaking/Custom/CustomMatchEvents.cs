namespace NetPlayLib.GameMatchMaking.Custom;

public sealed record CustomRoomInvite(string CustomMatchId, string InviteCode) : MatchmakingEvent
{
    #region Methods

    public override string ToString() => nameof(CustomRoomInvite);

    #endregion
}

public sealed record CustomRoomLeft(string CustomMatchId, string Reason) : MatchmakingEvent;

public sealed record CustomMatchStartFailed(string CustomMatchId, string ErrorCode, string ErrorMessage) : MatchmakingEvent;
