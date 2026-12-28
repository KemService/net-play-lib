using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Custom;

/// <summary>
/// Custom Match commands. Get it from <see cref="MatchmakingClient.Custom"/>. The room state arrives as <see cref="CustomRoomSnapshot"/> events.
/// </summary>
public sealed partial class CustomMatchClient
{
    #region Management

    /// <inheritdoc cref="KickMemberAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void KickMember(string gameCode, string customMatchId, string memberId) =>
        Task.Run(() => KickMemberAsync(gameCode, customMatchId, memberId)).GetAwaiter().GetResult();

    /// <summary>
    /// Removes a member from the room.
    /// </summary>
    /// <param name="gameCode">The game code.</param>
    /// <param name="customMatchId">The room.</param>
    /// <param name="memberId">The member.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="MatchmakingException">The server rejected the command. Match on <see cref="MatchmakingException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="MatchmakingOptions.RequestTimeout"/>, or the server stopped responding.</exception>
    /// <exception cref="System.IO.IOException">The connection is closed.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The network connection failed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>. Canceling during a send closes the connection.</exception>
    public Task KickMemberAsync(string gameCode, string customMatchId, string memberId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.KickCustomMatchMember, new { gameCode, customMatchId, memberId }, cancellationToken);

    /// <inheritdoc cref="RotateInviteCodeAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void RotateInviteCode(string gameCode, string customMatchId) =>
        Task.Run(() => RotateInviteCodeAsync(gameCode, customMatchId)).GetAwaiter().GetResult();

    /// <summary>
    /// Replaces the invite code. The new one arrives as <see cref="CustomRoomInvite"/>.
    /// </summary>
    /// <param name="gameCode">The game code.</param>
    /// <param name="customMatchId">The room.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="MatchmakingException">The server rejected the command. Match on <see cref="MatchmakingException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="MatchmakingOptions.RequestTimeout"/>, or the server stopped responding.</exception>
    /// <exception cref="System.IO.IOException">The connection is closed.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The network connection failed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>. Canceling during a send closes the connection.</exception>
    public Task RotateInviteCodeAsync(string gameCode, string customMatchId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.RotateCustomMatchCode, new { gameCode, customMatchId }, cancellationToken);

    /// <inheritdoc cref="ChangeTeamAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void ChangeTeam(string gameCode, string customMatchId, int team) =>
        Task.Run(() => ChangeTeamAsync(gameCode, customMatchId, team)).GetAwaiter().GetResult();

    /// <summary>
    /// Moves you to another team.
    /// </summary>
    /// <param name="gameCode">The game code.</param>
    /// <param name="customMatchId">The room.</param>
    /// <param name="team">The team number.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="MatchmakingException">The server rejected the command. Match on <see cref="MatchmakingException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="MatchmakingOptions.RequestTimeout"/>, or the server stopped responding.</exception>
    /// <exception cref="System.IO.IOException">The connection is closed.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The network connection failed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>. Canceling during a send closes the connection.</exception>
    public Task ChangeTeamAsync(string gameCode, string customMatchId, int team,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.ChangeCustomMatchTeam, new { gameCode, customMatchId, team }, cancellationToken);

    #endregion
}
