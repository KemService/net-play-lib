namespace NetPlayLib.GameMatchMaking.Custom;

public sealed record CustomRoomInvite(string CustomMatchId, string InviteCode) : MatchmakingEvent
{
    public override string ToString() => nameof(CustomRoomInvite);
}

public sealed record CustomRoomLeft(string CustomMatchId, string Reason) : MatchmakingEvent;

public sealed record CustomMatchStartFailed(string CustomMatchId, string ErrorCode, string ErrorMessage) : MatchmakingEvent;
