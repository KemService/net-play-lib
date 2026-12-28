using System.Text.Json;
using NetPlayLib.GameMatchMaking.Connection;
using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Solo;

/// <summary>
/// Solo Match commands. Get it from <see cref="MatchmakingClient.Solo"/>.
/// </summary>
public sealed partial class SoloMatchClient
{
    #region Fields

    private readonly MatchmakingConnection connection;

    #endregion

    #region Constructors

    internal SoloMatchClient(MatchmakingConnection connection) => this.connection = connection;

    #endregion

    #region Discovery

    /// <inheritdoc cref="ListModesAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public IReadOnlyList<MatchmakingMode> ListModes(string gameCode) =>
        Task.Run(() => ListModesAsync(gameCode)).GetAwaiter().GetResult();

    /// <summary>
    /// Lists the Solo Match modes that are enabled.
    /// </summary>
    /// <param name="gameCode">The game code.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="MatchmakingException">The server rejected the command. Match on <see cref="MatchmakingException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="MatchmakingOptions.RequestTimeout"/>, or the server stopped responding.</exception>
    /// <exception cref="System.IO.IOException">The connection is closed.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The network connection failed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>. Canceling during a send closes the connection.</exception>
    public Task<IReadOnlyList<MatchmakingMode>> ListModesAsync(string gameCode,
        CancellationToken cancellationToken = default) =>
        connection.ListModesAsync(MatchmakingOpcode.ListSoloMatchModes, gameCode, cancellationToken);

    #endregion

    #region Matching

    /// <inheritdoc cref="FindAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Find(string gameCode, string mode, string? region = null, JsonElement? userData = null) =>
        Task.Run(() => FindAsync(gameCode, mode, region, userData)).GetAwaiter().GetResult();

    /// <summary>
    /// Starts a search. Progress and the result arrive as events such as <see cref="MatchQueued"/> and <see cref="MatchFound"/>.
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
    public Task FindAsync(string gameCode, string mode, string? region = null, JsonElement? userData = null,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.FindSoloMatch, new { gameCode, mode, region, userData }, cancellationToken);

    /// <inheritdoc cref="CancelAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Cancel(string? ticketId = null) =>
        Task.Run(() => CancelAsync(ticketId)).GetAwaiter().GetResult();

    /// <summary>
    /// Cancels the search.
    /// </summary>
    /// <param name="ticketId">The ticket from <see cref="MatchQueued"/>.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="MatchmakingException">The server rejected the command. Match on <see cref="MatchmakingException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="MatchmakingOptions.RequestTimeout"/>, or the server stopped responding.</exception>
    /// <exception cref="System.IO.IOException">The connection is closed.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The network connection failed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>. Canceling during a send closes the connection.</exception>
    public Task CancelAsync(string? ticketId = null,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.CancelSoloMatch, new { ticketId }, cancellationToken);

    #endregion
}
