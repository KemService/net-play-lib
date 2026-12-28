namespace NetPlayLib.GameMatchMaking.Custom;

/// <summary>
/// The whole room. Replace your previous view with it.
/// </summary>
/// <param name="GameCode">The game.</param>
/// <param name="CustomMatchId">The room.</param>
/// <param name="Mode">The mode.</param>
/// <param name="Region">The region.</param>
/// <param name="Public">Whether the room is listed.</param>
/// <param name="HostId">The member who hosts the room.</param>
/// <param name="State">The room state, as named by the server.</param>
/// <param name="Members">The members.</param>
/// <param name="ReadyId">Identifies the current ready check.</param>
/// <param name="ReadyDeadline">End of the ready check, in Unix milliseconds, or 0.</param>
/// <param name="ExpiresAt">When an idle room is disbanded, in Unix milliseconds, or 0.</param>
/// <param name="ReturnBy">When away members are removed, in Unix milliseconds, or 0.</param>
public sealed record CustomRoomSnapshot(string GameCode, string CustomMatchId, string Mode, string Region, bool Public, string HostId,
    string State, IReadOnlyList<CustomRoomMember> Members, string ReadyId, long ReadyDeadline,
    long ExpiresAt, long ReturnBy) : MatchmakingEvent;
