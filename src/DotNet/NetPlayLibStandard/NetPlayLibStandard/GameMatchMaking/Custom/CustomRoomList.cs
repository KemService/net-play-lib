namespace NetPlayLib.GameMatchMaking.Custom;

public sealed record CustomRoomList(string GameCode, int Page, int PageSize, long Total, IReadOnlyList<CustomRoomSummary> Items);

public sealed record CustomRoomSummary(string CustomMatchId, string Mode, string Region, int MemberCount, int Capacity);
