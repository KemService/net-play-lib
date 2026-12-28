namespace NetPlayLib.GameMatchMaking.Team;

/// <summary>
/// The invite code of your team. It is a secret.
/// </summary>
/// <param name="InviteCode">Share it with the players you want in the team.</param>
public sealed record TeamInvite(string InviteCode) : MatchmakingEvent
{
    #region Methods

    /// <summary>
    /// Returns the type name only, so that no secret reaches a log.
    /// </summary>
    public override string ToString() => nameof(TeamInvite);

    #endregion
}

/// <summary>
/// You are no longer in the team.
/// </summary>
/// <param name="Reason">Why, or null when you left on purpose.</param>
public sealed record TeamLeft(string? Reason) : MatchmakingEvent;
