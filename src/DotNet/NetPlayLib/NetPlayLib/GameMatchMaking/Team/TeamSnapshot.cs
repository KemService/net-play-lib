namespace NetPlayLib.GameMatchMaking.Team;

/// <summary>
/// The whole team as you see it. Replace your previous view with it.
/// </summary>
/// <param name="GameCode">The game.</param>
/// <param name="Mode">The mode.</param>
/// <param name="Region">The region.</param>
/// <param name="State">The team state, as named by the server.</param>
/// <param name="Members">The members.</param>
/// <param name="YouIndex">Your position in <paramref name="Members"/>.</param>
/// <param name="LeaderIndex">The leader's position in <paramref name="Members"/>.</param>
/// <param name="Searching">Whether the team is searching.</param>
/// <param name="InMatch">Whether the team is in a match.</param>
/// <param name="ReadyId">Identifies the current ready check.</param>
/// <param name="ReadyDeadline">End of the ready check, in Unix milliseconds, or 0.</param>
/// <param name="ExpiresAt">When an idle team is disbanded, in Unix milliseconds, or 0.</param>
/// <param name="ReturnBy">When away members are removed, in Unix milliseconds, or 0.</param>
/// <param name="InviteCode">The invite code, when you may see it. It is a secret.</param>
/// <param name="StartError">The <c>error_code</c> of a search that failed to start, or null.</param>
public sealed record TeamSnapshot(string GameCode, string Mode, string Region, string State, IReadOnlyList<TeamMember> Members,
    int YouIndex, int LeaderIndex, bool Searching, bool InMatch, string ReadyId, long ReadyDeadline,
    long ExpiresAt, long ReturnBy, string? InviteCode, string? StartError) : MatchmakingEvent
{
    #region Methods

    /// <summary>
    /// Returns the type name only, so that no secret reaches a log.
    /// </summary>
    public override string ToString() => nameof(TeamSnapshot);

    #endregion
}
