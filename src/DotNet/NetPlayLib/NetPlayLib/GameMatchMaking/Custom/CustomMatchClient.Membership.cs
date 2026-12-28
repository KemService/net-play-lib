using System.Text.Json;
using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Custom;

/// <summary>
/// Custom Match commands. Get it from <see cref="MatchmakingClient.Custom"/>. The room state arrives as <see cref="CustomRoomSnapshot"/> events.
/// </summary>
public sealed partial class CustomMatchClient
{
    #region Membership

    /// <inheritdoc cref="CreateAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Create(string gameCode, string mode, bool? isPublic = null, string? region = null, JsonElement? userData = null) =>
        Task.Run(() => CreateAsync(gameCode, mode, isPublic, region, userData)).GetAwaiter().GetResult();

    /// <summary>
    /// Creates a room.
    /// </summary>
    /// <param name="gameCode">The game code.</param>
    /// <param name="mode">The mode ID from <c>ListModesAsync</c>.</param>
    /// <param name="isPublic">Whether the room is listed, or null for the server default.</param>
    /// <param name="region">The region, or null for the server default.</param>
    /// <param name="userData">Data about the player that is passed to the game server.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="MatchmakingException">The server rejected the command. Match on <see cref="MatchmakingException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="MatchmakingOptions.RequestTimeout"/>, or the server stopped responding.</exception>
    /// <exception cref="System.IO.IOException">The connection is closed.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The network connection failed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>. Canceling during a send closes the connection.</exception>
    public Task CreateAsync(string gameCode, string mode, bool? isPublic = null, string? region = null, JsonElement? userData = null,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.CreateCustomMatch, new { gameCode, mode, @public = isPublic, region, userData }, cancellationToken);

    /// <inheritdoc cref="JoinPublicRoomAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void JoinPublicRoom(string gameCode, string customMatchId, JsonElement? userData = null) =>
        Task.Run(() => JoinPublicRoomAsync(gameCode, customMatchId, userData)).GetAwaiter().GetResult();

    /// <summary>
    /// Joins a public room.
    /// </summary>
    /// <param name="gameCode">The game code.</param>
    /// <param name="customMatchId">The room.</param>
    /// <param name="userData">Data about the player that is passed to the game server.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="MatchmakingException">The server rejected the command. Match on <see cref="MatchmakingException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="MatchmakingOptions.RequestTimeout"/>, or the server stopped responding.</exception>
    /// <exception cref="System.IO.IOException">The connection is closed.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The network connection failed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>. Canceling during a send closes the connection.</exception>
    public Task JoinPublicRoomAsync(string gameCode, string customMatchId, JsonElement? userData = null,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.JoinCustomMatch, new { gameCode, customMatchId, userData }, cancellationToken);

    /// <inheritdoc cref="JoinByInviteAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void JoinByInvite(string gameCode, string inviteCode, JsonElement? userData = null) =>
        Task.Run(() => JoinByInviteAsync(gameCode, inviteCode, userData)).GetAwaiter().GetResult();

    /// <summary>
    /// Joins a room with its invite code.
    /// </summary>
    /// <param name="gameCode">The game code.</param>
    /// <param name="inviteCode">The invite code.</param>
    /// <param name="userData">Data about the player that is passed to the game server.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="MatchmakingException">The server rejected the command. Match on <see cref="MatchmakingException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="MatchmakingOptions.RequestTimeout"/>, or the server stopped responding.</exception>
    /// <exception cref="System.IO.IOException">The connection is closed.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The network connection failed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>. Canceling during a send closes the connection.</exception>
    public Task JoinByInviteAsync(string gameCode, string inviteCode, JsonElement? userData = null,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.JoinCustomMatch, new { gameCode, inviteCode, userData }, cancellationToken);

    /// <inheritdoc cref="LeaveAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Leave(string gameCode, string customMatchId) =>
        Task.Run(() => LeaveAsync(gameCode, customMatchId)).GetAwaiter().GetResult();

    /// <summary>
    /// Leaves the room.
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
    public Task LeaveAsync(string gameCode, string customMatchId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.LeaveCustomMatch, new { gameCode, customMatchId }, cancellationToken);

    #endregion
}
