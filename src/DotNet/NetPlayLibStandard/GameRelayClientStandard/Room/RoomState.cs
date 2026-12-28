namespace NetPlayLib.GameRelay.Room;

public static class RoomType
{
    #region Fields

    public const string Direct = "direct";
    public const string Matchmaking = "matchmaking";

    #endregion
}

public static class RoomStage
{
    #region Fields

    public const string WaitingForPlayers = "waiting_for_players";
    public const string InMatch = "in_match";

    #endregion
}

public sealed record RoomPlayer(ushort PeerId, string? PlayerId, int? Team, bool Connected);

/// <summary>An immutable view of the room. The client replaces it as events arrive.</summary>
public sealed record RoomState(string RoomId, string RoomType, string Stage, ushort PeerId, ushort? MasterPeerId,
    IReadOnlyList<RoomPlayer> Players, bool Locked, DateTimeOffset? StartDeadlineAt, DateTimeOffset? StartedAt,
    string? InviteCode, string ReconnectToken)
{
    #region Fields

    /// <summary>Matchmaking <c>user_data</c> by player ID. Filled by <c>USER_DATA</c> events.</summary>
    [Newtonsoft.Json.JsonIgnore]
    public IReadOnlyDictionary<string, Newtonsoft.Json.Linq.JToken> UserData { get; init; } =
        new Dictionary<string, Newtonsoft.Json.Linq.JToken>();

    public bool IsMaster => MasterPeerId == PeerId;

    #endregion

    #region Methods

    // The reconnect token and invite code are secrets.
    public override string ToString() => nameof(RoomState);

    #endregion
}
