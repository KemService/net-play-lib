using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Custom;

/// <summary>
/// Custom Match commands. Get it from <see cref="MatchmakingClient.Custom"/>. The room state arrives as <see cref="CustomRoomSnapshot"/> events.
/// </summary>
public sealed partial class CustomMatchClient
{
    #region Discovery

    /// <inheritdoc cref="ListModesAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public IReadOnlyList<MatchmakingMode> ListModes(string gameCode) =>
        Task.Run(() => ListModesAsync(gameCode)).GetAwaiter().GetResult();

    /// <summary>
    /// Lists the Custom Match modes that are enabled.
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
        connection.ListModesAsync(MatchmakingOpcode.ListCustomMatchModes, gameCode, cancellationToken);

    /// <inheritdoc cref="ListPublicRoomsAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public CustomRoomList ListPublicRooms(string gameCode, int? page = null, int? pageSize = null) =>
        Task.Run(() => ListPublicRoomsAsync(gameCode, page, pageSize)).GetAwaiter().GetResult();

    /// <summary>
    /// Lists public rooms, one page at a time.
    /// </summary>
    /// <param name="gameCode">The game code.</param>
    /// <param name="page">The page number, or null for the server default.</param>
    /// <param name="pageSize">Rooms per page, or null for the server default.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="MatchmakingException">The server rejected the command. Match on <see cref="MatchmakingException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="MatchmakingOptions.RequestTimeout"/>, or the server stopped responding.</exception>
    /// <exception cref="System.IO.IOException">The connection is closed.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The network connection failed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>. Canceling during a send closes the connection.</exception>
    public async Task<CustomRoomList> ListPublicRoomsAsync(string gameCode, int? page = null, int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        var data = await connection.CommandAsync(MatchmakingOpcode.ListCustomMatches,
            new { gameCode, page, pageSize }, cancellationToken).ConfigureAwait(false);
        return MatchmakingFrameCodec.Read<CustomRoomList>(data);
    }

    #endregion
}
