namespace NetPlayLib.GameRelay.Room;

/// <summary>
/// Values of <see cref="RoomState.RoomType"/>.
/// </summary>
public static class RoomType
{
    #region Fields

    /// <summary>
    /// A room created over HTTP and joined with an invite code.
    /// </summary>
    public const string Direct = "direct";
    /// <summary>
    /// A room allocated by Matchmaking.
    /// </summary>
    public const string Matchmaking = "matchmaking";

    #endregion
}

/// <summary>
/// Values of <see cref="RoomState.Stage"/>.
/// </summary>
public static class RoomStage
{
    #region Fields

    /// <summary>
    /// The match has not started.
    /// </summary>
    public const string WaitingForPlayers = "waiting_for_players";
    /// <summary>
    /// The match is running.
    /// </summary>
    public const string InMatch = "in_match";

    #endregion
}

/// <summary>
/// A player in the room.
/// </summary>
/// <param name="PeerId">The connection's ID in this room.</param>
/// <param name="PlayerId">The Matchmaking user ID, or null in a Direct room.</param>
/// <param name="Team">The team, or null in a Direct room.</param>
/// <param name="Connected">Whether the player is connected now.</param>
public sealed record RoomPlayer(ushort PeerId, string? PlayerId, int? Team, bool Connected);

/// <summary>
/// An immutable view of the room. The client replaces it as events arrive.
/// </summary>
/// <param name="RoomId">The room.</param>
/// <param name="RoomType">See <see cref="Room.RoomType"/>.</param>
/// <param name="Stage">See <see cref="RoomStage"/>.</param>
/// <param name="PeerId">Your ID in this room.</param>
/// <param name="MasterPeerId">The Master, or null while there is none.</param>
/// <param name="Players">The players.</param>
/// <param name="Locked">Whether new guests are refused.</param>
/// <param name="StartDeadlineAt">Deadline for the match to start, if any.</param>
/// <param name="StartedAt">When the match started, or null.</param>
/// <param name="InviteCode">The invite code, when you may see it. It is a secret.</param>
/// <param name="ReconnectToken">Secret for <see cref="RelayClient.ReconnectAsync"/>.</param>
public sealed record RoomState(string RoomId, string RoomType, string Stage, ushort PeerId, ushort? MasterPeerId,
    IReadOnlyList<RoomPlayer> Players, bool Locked, DateTimeOffset? StartDeadlineAt, DateTimeOffset? StartedAt,
    string? InviteCode, string ReconnectToken)
{
    #region Fields

    /// <summary>Matchmaking <c>user_data</c> by player ID. Filled by <c>USER_DATA</c> events.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public IReadOnlyDictionary<string, System.Text.Json.JsonElement> UserData { get; init; } =
        new Dictionary<string, System.Text.Json.JsonElement>();

    /// <summary>
    /// Whether you are the Master. Check it before calling Master-only methods.
    /// </summary>
    public bool IsMaster => MasterPeerId == PeerId;

    #endregion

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
    // The reconnect token and invite code are secrets.
    public override string ToString() => nameof(RoomState);

    #endregion
}
