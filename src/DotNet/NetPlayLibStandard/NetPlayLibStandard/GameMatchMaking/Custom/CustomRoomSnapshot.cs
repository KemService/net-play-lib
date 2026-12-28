namespace NetPlayLib.GameMatchMaking.Custom;

public sealed record CustomRoomSnapshot(string GameCode, string CustomMatchId, string Mode, string Region, bool Public, string HostId,
    string State, IReadOnlyList<CustomRoomMember> Members, string ReadyId, long ReadyDeadline,
    long ExpiresAt, long ReturnBy) : MatchmakingEvent;
