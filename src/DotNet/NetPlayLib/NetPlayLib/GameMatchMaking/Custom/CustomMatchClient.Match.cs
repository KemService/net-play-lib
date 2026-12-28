using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Custom;

/// <summary>
/// Custom Match commands. Get it from <see cref="MatchmakingClient.Custom"/>. The room state arrives as <see cref="CustomRoomSnapshot"/> events.
/// </summary>
public sealed partial class CustomMatchClient
{
    #region Matching

    /// <inheritdoc cref="StartAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Start(string gameCode, string customMatchId) =>
        Task.Run(() => StartAsync(gameCode, customMatchId)).GetAwaiter().GetResult();

    /// <summary>
    /// Starts the match.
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
    public Task StartAsync(string gameCode, string customMatchId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.StartCustomMatch, new { gameCode, customMatchId }, cancellationToken);

    /// <inheritdoc cref="SetReadyAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void SetReady(string gameCode, string customMatchId, string readyId, bool ready) =>
        Task.Run(() => SetReadyAsync(gameCode, customMatchId, readyId, ready)).GetAwaiter().GetResult();

    /// <summary>
    /// Answers the ready check.
    /// </summary>
    /// <param name="gameCode">The game code.</param>
    /// <param name="customMatchId">The room.</param>
    /// <param name="readyId">The <see cref="CustomRoomSnapshot.ReadyId"/> being answered.</param>
    /// <param name="ready">Whether you are ready.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="MatchmakingException">The server rejected the command. Match on <see cref="MatchmakingException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="MatchmakingOptions.RequestTimeout"/>, or the server stopped responding.</exception>
    /// <exception cref="System.IO.IOException">The connection is closed.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The network connection failed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>. Canceling during a send closes the connection.</exception>
    public Task SetReadyAsync(string gameCode, string customMatchId, string readyId, bool ready,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.CustomMatchReady, new { gameCode, customMatchId, readyId, ready }, cancellationToken);

    /// <inheritdoc cref="ReturnAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Return(string gameCode, string customMatchId) =>
        Task.Run(() => ReturnAsync(gameCode, customMatchId)).GetAwaiter().GetResult();

    /// <summary>
    /// Tells the server you are back in the room after a match.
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
    public Task ReturnAsync(string gameCode, string customMatchId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.CustomMatchReturn, new { gameCode, customMatchId }, cancellationToken);

    #endregion
}
