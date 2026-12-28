namespace NetPlayLib.GameRelay.Http;

/// <summary>
/// A new Direct room. Join with <see cref="JoinToken"/> within <see cref="TokenTtlSeconds"/>.
/// </summary>
/// <param name="RoomId">The room.</param>
/// <param name="InviteCode">Secret that guests join with.</param>
/// <param name="JoinToken">Secret that the creator joins with.</param>
/// <param name="TokenTtlSeconds">Lifetime of the join token in seconds.</param>
public sealed record DirectRoom(string RoomId, string InviteCode, string JoinToken, int TokenTtlSeconds)
{
    #region Methods

    /// <summary>
    /// Returns the type name only, so that no secret reaches a log.
    /// </summary>
    /// <summary>
    /// Returns the type name only, so that no secret reaches a log.
    /// </summary>
    /// <summary>
    /// Returns the type name only, so that no secret reaches a log.
    /// </summary>
    /// <summary>
    /// Returns the type name only, so that no secret reaches a log.
    /// </summary>
    // The invite code and join token are secrets.
    public override string ToString() => nameof(DirectRoom);

    #endregion
}
