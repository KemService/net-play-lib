namespace NetPlayLib.GameMatchMaking.Team;

/// <summary>
/// A member of a team.
/// </summary>
/// <param name="MemberId">The member.</param>
/// <param name="Ready">Whether the member is ready.</param>
/// <param name="Away">Whether the member has not yet returned from a match.</param>
public sealed record TeamMember(string MemberId, bool Ready, bool Away);
