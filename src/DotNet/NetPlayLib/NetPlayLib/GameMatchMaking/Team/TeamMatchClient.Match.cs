using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Team;

/// <summary>
/// Team Match commands. Get it from <see cref="MatchmakingClient.Team"/>. The team state arrives as <see cref="TeamSnapshot"/> events.
/// </summary>
public sealed partial class TeamMatchClient
{
    #region Matching

    /// <inheritdoc cref="FindAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Find(string gameCode) =>
        Task.Run(() => FindAsync(gameCode)).GetAwaiter().GetResult();

    /// <summary>
    /// Opens a ready check; the team searches once everyone is ready.
    /// </summary>
    /// <param name="gameCode">The game code.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="MatchmakingException">The server rejected the command. Match on <see cref="MatchmakingException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="MatchmakingOptions.RequestTimeout"/>, or the server stopped responding.</exception>
    /// <exception cref="System.IO.IOException">The connection is closed.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The network connection failed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>. Canceling during a send closes the connection.</exception>
    public Task FindAsync(string gameCode,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.FindTeamMatch, new { gameCode }, cancellationToken);

    /// <inheritdoc cref="CancelAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Cancel(string gameCode) =>
        Task.Run(() => CancelAsync(gameCode)).GetAwaiter().GetResult();

    /// <summary>
    /// Cancels the ready check or the search.
    /// </summary>
    /// <param name="gameCode">The game code.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="MatchmakingException">The server rejected the command. Match on <see cref="MatchmakingException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="MatchmakingOptions.RequestTimeout"/>, or the server stopped responding.</exception>
    /// <exception cref="System.IO.IOException">The connection is closed.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The network connection failed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>. Canceling during a send closes the connection.</exception>
    public Task CancelAsync(string gameCode,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.CancelTeamMatch, new { gameCode }, cancellationToken);

    /// <inheritdoc cref="SetReadyAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void SetReady(string gameCode, string readyId, bool ready) =>
        Task.Run(() => SetReadyAsync(gameCode, readyId, ready)).GetAwaiter().GetResult();

    /// <summary>
    /// Answers the ready check.
    /// </summary>
    /// <param name="gameCode">The game code.</param>
    /// <param name="readyId">The <see cref="TeamSnapshot.ReadyId"/> being answered.</param>
    /// <param name="ready">False returns the team to waiting.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="MatchmakingException">The server rejected the command. Match on <see cref="MatchmakingException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="MatchmakingOptions.RequestTimeout"/>, or the server stopped responding.</exception>
    /// <exception cref="System.IO.IOException">The connection is closed.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The network connection failed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>. Canceling during a send closes the connection.</exception>
    public Task SetReadyAsync(string gameCode, string readyId, bool ready,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.TeamMatchReady, new { gameCode, readyId, ready }, cancellationToken);

    /// <inheritdoc cref="ReturnAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Return(string gameCode) =>
        Task.Run(() => ReturnAsync(gameCode)).GetAwaiter().GetResult();

    /// <summary>
    /// Tells the server you are back on the team screen after a match.
    /// </summary>
    /// <param name="gameCode">The game code.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="MatchmakingException">The server rejected the command. Match on <see cref="MatchmakingException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="MatchmakingOptions.RequestTimeout"/>, or the server stopped responding.</exception>
    /// <exception cref="System.IO.IOException">The connection is closed.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The network connection failed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>. Canceling during a send closes the connection.</exception>
    public Task ReturnAsync(string gameCode,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.TeamMatchReturn, new { gameCode }, cancellationToken);

    #endregion
}
