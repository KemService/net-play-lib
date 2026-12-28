using System.Text.Json;
using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Team;

/// <summary>
/// Team Match commands. Get it from <see cref="MatchmakingClient.Team"/>. The team state arrives as <see cref="TeamSnapshot"/> events.
/// </summary>
public sealed partial class TeamMatchClient
{
    #region Membership

    /// <inheritdoc cref="CreateAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Create(string gameCode, string mode, string? region = null, JsonElement? userData = null) =>
        Task.Run(() => CreateAsync(gameCode, mode, region, userData)).GetAwaiter().GetResult();

    /// <summary>
    /// Creates a team and makes you its leader.
    /// </summary>
    /// <param name="gameCode">The game code.</param>
    /// <param name="mode">The mode ID from <c>ListModesAsync</c>.</param>
    /// <param name="region">The region, or null for the server default.</param>
    /// <param name="userData">Data about the player that is passed to the game server.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="MatchmakingException">The server rejected the command. Match on <see cref="MatchmakingException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="MatchmakingOptions.RequestTimeout"/>, or the server stopped responding.</exception>
    /// <exception cref="System.IO.IOException">The connection is closed.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The network connection failed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>. Canceling during a send closes the connection.</exception>
    public Task CreateAsync(string gameCode, string mode, string? region = null, JsonElement? userData = null,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.CreateTeamMatch, new { gameCode, mode, region, userData }, cancellationToken);

    /// <inheritdoc cref="JoinAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Join(string gameCode, string inviteCode, JsonElement? userData = null) =>
        Task.Run(() => JoinAsync(gameCode, inviteCode, userData)).GetAwaiter().GetResult();

    /// <summary>
    /// Joins a team with its invite code.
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
    public Task JoinAsync(string gameCode, string inviteCode, JsonElement? userData = null,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.JoinTeamMatch, new { gameCode, inviteCode, userData }, cancellationToken);

    /// <inheritdoc cref="LeaveAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Leave(string gameCode) =>
        Task.Run(() => LeaveAsync(gameCode)).GetAwaiter().GetResult();

    /// <summary>
    /// Leaves the team.
    /// </summary>
    /// <param name="gameCode">The game code.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="MatchmakingException">The server rejected the command. Match on <see cref="MatchmakingException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="MatchmakingOptions.RequestTimeout"/>, or the server stopped responding.</exception>
    /// <exception cref="System.IO.IOException">The connection is closed.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The network connection failed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>. Canceling during a send closes the connection.</exception>
    public Task LeaveAsync(string gameCode,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.LeaveTeamMatch, new { gameCode }, cancellationToken);

    #endregion
}
