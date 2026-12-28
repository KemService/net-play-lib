namespace NetPlayLib.GameRelay.Http;

/// <summary>A new Direct room. Join with <see cref="JoinToken"/> within <see cref="TokenTtlSeconds"/>.</summary>
public sealed record DirectRoom(string RoomId, string InviteCode, string JoinToken, int TokenTtlSeconds)
{
    #region Methods

    // The invite code and join token are secrets.
    public override string ToString() => nameof(DirectRoom);

    #endregion
}
