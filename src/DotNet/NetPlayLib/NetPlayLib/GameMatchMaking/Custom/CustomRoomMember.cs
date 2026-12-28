namespace NetPlayLib.GameMatchMaking.Custom;

/// <summary>
/// A member of a room.
/// </summary>
/// <param name="MemberId">The member.</param>
/// <param name="Team">The team.</param>
/// <param name="IsBot">Whether it is a bot.</param>
/// <param name="Ready">Whether the member is ready.</param>
/// <param name="Away">Whether the member has not yet returned from a match.</param>
public sealed record CustomRoomMember(string MemberId, int Team, bool IsBot, bool Ready, bool Away);
