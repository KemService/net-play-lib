using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Custom;

/// <summary>
/// Custom Match commands. Get it from <see cref="MatchmakingClient.Custom"/>. The room state arrives as <see cref="CustomRoomSnapshot"/> events.
/// </summary>
public sealed partial class CustomMatchClient
{
    #region Bots

    /// <inheritdoc cref="AddBotAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void AddBot(string gameCode, string customMatchId, int? team = null) =>
        Task.Run(() => AddBotAsync(gameCode, customMatchId, team)).GetAwaiter().GetResult();

    /// <summary>
    /// Adds a bot to the room.
    /// </summary>
    /// <param name="gameCode">The game code.</param>
    /// <param name="customMatchId">The room.</param>
    /// <param name="team">The team, or null to let the server choose.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="MatchmakingException">The server rejected the command. Match on <see cref="MatchmakingException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="MatchmakingOptions.RequestTimeout"/>, or the server stopped responding.</exception>
    /// <exception cref="System.IO.IOException">The connection is closed.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The network connection failed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>. Canceling during a send closes the connection.</exception>
    public Task AddBotAsync(string gameCode, string customMatchId, int? team = null,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.AddCustomMatchBot, new { gameCode, customMatchId, team }, cancellationToken);

    /// <inheritdoc cref="RemoveBotAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void RemoveBot(string gameCode, string customMatchId, string memberId) =>
        Task.Run(() => RemoveBotAsync(gameCode, customMatchId, memberId)).GetAwaiter().GetResult();

    /// <summary>
    /// Removes a bot.
    /// </summary>
    /// <param name="gameCode">The game code.</param>
    /// <param name="customMatchId">The room.</param>
    /// <param name="memberId">The bot's member ID.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="MatchmakingException">The server rejected the command. Match on <see cref="MatchmakingException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="MatchmakingOptions.RequestTimeout"/>, or the server stopped responding.</exception>
    /// <exception cref="System.IO.IOException">The connection is closed.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The network connection failed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>. Canceling during a send closes the connection.</exception>
    public Task RemoveBotAsync(string gameCode, string customMatchId, string memberId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.RemoveCustomMatchBot, new { gameCode, customMatchId, memberId }, cancellationToken);

    #endregion
}
