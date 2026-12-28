namespace NetPlayLib.GameMatchMaking.Custom;

public sealed record CustomRoomMember(string MemberId, int Team, bool IsBot, bool Ready, bool Away);
