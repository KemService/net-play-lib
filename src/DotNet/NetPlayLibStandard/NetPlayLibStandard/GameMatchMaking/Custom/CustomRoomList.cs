namespace NetPlayLib.GameMatchMaking.Custom;

/// <summary>
/// One page of public rooms.
/// </summary>
/// <param name="GameCode">The game.</param>
/// <param name="Page">The page number.</param>
/// <param name="PageSize">Rooms per page.</param>
/// <param name="Total">Number of public rooms.</param>
/// <param name="Items">The rooms on this page.</param>
public sealed record CustomRoomList(string GameCode, int Page, int PageSize, long Total, IReadOnlyList<CustomRoomSummary> Items);

/// <summary>
/// A public room in a list.
/// </summary>
/// <param name="CustomMatchId">Pass it to <see cref="CustomMatchClient.JoinPublicRoomAsync"/>.</param>
/// <param name="Mode">The mode.</param>
/// <param name="Region">The region.</param>
/// <param name="MemberCount">Members now.</param>
/// <param name="Capacity">Maximum members.</param>
public sealed record CustomRoomSummary(string CustomMatchId, string Mode, string Region, int MemberCount, int Capacity);
