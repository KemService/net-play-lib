namespace NetPlayLib.GameMatchMaking.Custom;

/// <summary>
/// The invite code of your room. It is a secret.
/// </summary>
/// <param name="CustomMatchId">The room.</param>
/// <param name="InviteCode">Share it with the players you want in the room.</param>
public sealed record CustomRoomInvite(string CustomMatchId, string InviteCode) : MatchmakingEvent
{
    #region Methods

    /// <summary>
    /// Returns the type name only, so that no secret reaches a log.
    /// </summary>
    public override string ToString() => nameof(CustomRoomInvite);

    #endregion
}

/// <summary>
/// You are no longer in the room.
/// </summary>
/// <param name="CustomMatchId">The room.</param>
/// <param name="Reason">Why, as named by the server.</param>
public sealed record CustomRoomLeft(string CustomMatchId, string Reason) : MatchmakingEvent;

/// <summary>
/// The room could not start its match.
/// </summary>
/// <param name="CustomMatchId">The room.</param>
/// <param name="ErrorCode">The server's <c>error_code</c>.</param>
/// <param name="ErrorMessage">The server's message.</param>
public sealed record CustomMatchStartFailed(string CustomMatchId, string ErrorCode, string ErrorMessage) : MatchmakingEvent;
