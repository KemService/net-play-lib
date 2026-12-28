namespace NetPlayLib.GameMatchMaking;

/// <summary>
/// A match is ready: connect to the Game Logic Server and join with <see cref="JoinToken"/>. The token is a secret.
/// </summary>
/// <param name="TicketId">The queue ticket, when the match came from a queue.</param>
/// <param name="CustomMatchId">The room, when the match came from a Custom Match.</param>
/// <param name="MatchId">The match.</param>
/// <param name="GameCode">The game.</param>
/// <param name="Mode">The mode.</param>
/// <param name="Region">The region.</param>
/// <param name="ServerId">The assigned game server.</param>
/// <param name="ServerHost">The host to connect to.</param>
/// <param name="ServerPort">The port to connect to.</param>
/// <param name="Team">Your team.</param>
/// <param name="JoinToken">The secret to join with, for example <c>RelayClient.JoinMatchAsync</c>.</param>
/// <param name="ExpiresAt">When the join token expires, in Unix seconds, or null.</param>
/// <param name="Players">Everyone in the match.</param>
public sealed record MatchFound(string? TicketId, string? CustomMatchId, string MatchId, string GameCode, string Mode, string Region,
    string ServerId, string ServerHost, int ServerPort, int Team, string JoinToken, long? ExpiresAt,
    IReadOnlyList<MatchPlayer> Players) : MatchmakingEvent
{
    #region Methods

    /// <summary>
    /// Returns the type name only, so that no secret reaches a log.
    /// </summary>
    public override string ToString() => nameof(MatchFound);

    #endregion
}

/// <summary>
/// A participant of a match.
/// </summary>
/// <param name="UserId">The user ID.</param>
/// <param name="Team">The team.</param>
/// <param name="IsBot">Whether it is a bot.</param>
public sealed record MatchPlayer(string UserId, int Team, bool IsBot);
