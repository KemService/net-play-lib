using NetPlayLib.GameRelay.Connection;
using NetPlayLib.GameRelay.Events;
using NetPlayLib.GameRelay.Protocol;
using NetPlayLib.GameRelay.Room;

namespace NetPlayLib.GameRelay;

/// <summary>One seat in a relay room, over one connection.</summary>
public sealed partial class RelayClient : IDisposable, IAsyncDisposable
{
    #region Fields

    private readonly RelayConnection connection;

    /// <summary>The latest room state. Read <see cref="RoomState.ReconnectToken"/> here after joining.</summary>
    public RoomState State => connection.State;

    #endregion

    #region Constructors

    private RelayClient(RelayConnection connection)
    {
        this.connection = connection;
    }

    #endregion

    #region Events

    /// <summary>
    /// Reads room events and game messages in wire order until the connection ends. Use a single consumer per connection. It completes normally after you leave or dispose.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="RelayClosedException">The server or the network dropped the connection. <see cref="RelayClosedException.CanReconnect"/> tells whether to reconnect.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.IO.IOException">The events were not read fast enough.</exception>
    /// <exception cref="System.OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
    public IAsyncEnumerable<RelayEvent> ReadEventsAsync(CancellationToken cancellationToken = default) =>
        connection.ReadEventsAsync(cancellationToken);

    /// <inheritdoc cref="ReadEventsAsync"/>
    /// <remarks>Blocks the calling thread whenever the next event is unavailable.</remarks>
    public IEnumerable<RelayEvent> ReadEvents()
    {
        var reader = ReadEventsAsync().GetAsyncEnumerator();
        try
        {
            while (Task.Run(async () => await reader.MoveNextAsync()).GetAwaiter().GetResult())
                yield return reader.Current;
        }
        finally
        {
            Task.Run(async () => await reader.DisposeAsync()).GetAwaiter().GetResult();
        }
    }

    #endregion

    #region Joining

    /// <inheritdoc cref="JoinMatchAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public static RelayClient JoinMatch(RelayOptions options, string joinToken) =>
        Task.Run(() => JoinMatchAsync(options, joinToken)).GetAwaiter().GetResult();

    /// <summary>
    /// Joins a room that Matchmaking allocated.
    /// </summary>
    /// <param name="options">Connection settings.</param>
    /// <param name="joinToken"><c>MatchFound.JoinToken</c>.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The joined seat. Dispose it when done.</returns>
    /// <exception cref="RelayException">The server refused the join, for example <c>INVALID_TOKEN</c>. Match on <see cref="RelayException.ErrorCode"/>.</exception>
    /// <exception cref="System.ArgumentException">The token or code is empty, or the endpoint scheme is not supported.</exception>
    /// <exception cref="System.ArgumentNullException"><paramref name="options"/> or the token or code is null.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException">A limit in the options is invalid.</exception>
    /// <exception cref="System.TimeoutException">Connecting or joining took longer than <see cref="RelayOptions.RequestTimeout"/>.</exception>
    /// <exception cref="System.IO.IOException">The connection failed or was closed.</exception>
    /// <exception cref="System.Net.Sockets.SocketException">The server could not be reached over TCP or KCP.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The server could not be reached over WebSocket.</exception>
    /// <exception cref="System.Security.Authentication.AuthenticationException">The TLS handshake failed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server does not speak the expected protocol.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>.</exception>
    public static Task<RelayClient> JoinMatchAsync(RelayOptions options, string joinToken,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(joinToken))
            throw new ArgumentException("A non-empty value is required.", nameof(joinToken));
        return ConnectAsync(options, RelayOpcode.AuthJoin, new { joinToken }, cancellationToken);
    }

    /// <inheritdoc cref="JoinDirectMasterAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public static RelayClient JoinDirectMaster(RelayOptions options, string joinToken) =>
        Task.Run(() => JoinDirectMasterAsync(options, joinToken)).GetAwaiter().GetResult();

    /// <summary>
    /// Joins a Direct room as its creator.
    /// </summary>
    /// <param name="options">Connection settings.</param>
    /// <param name="joinToken"><see cref="Http.DirectRoom.JoinToken"/>.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The joined seat. Dispose it when done.</returns>
    /// <exception cref="RelayException">The server refused the join, for example <c>INVALID_TOKEN</c>. Match on <see cref="RelayException.ErrorCode"/>.</exception>
    /// <exception cref="System.ArgumentException">The token or code is empty, or the endpoint scheme is not supported.</exception>
    /// <exception cref="System.ArgumentNullException"><paramref name="options"/> or the token or code is null.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException">A limit in the options is invalid.</exception>
    /// <exception cref="System.TimeoutException">Connecting or joining took longer than <see cref="RelayOptions.RequestTimeout"/>.</exception>
    /// <exception cref="System.IO.IOException">The connection failed or was closed.</exception>
    /// <exception cref="System.Net.Sockets.SocketException">The server could not be reached over TCP or KCP.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The server could not be reached over WebSocket.</exception>
    /// <exception cref="System.Security.Authentication.AuthenticationException">The TLS handshake failed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server does not speak the expected protocol.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>.</exception>
    public static Task<RelayClient> JoinDirectMasterAsync(RelayOptions options, string joinToken,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(joinToken))
            throw new ArgumentException("A non-empty value is required.", nameof(joinToken));
        return ConnectAsync(options, RelayOpcode.JoinDirectMaster, new { joinToken }, cancellationToken);
    }

    /// <inheritdoc cref="JoinDirectGuestAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public static RelayClient JoinDirectGuest(RelayOptions options, string inviteCode) =>
        Task.Run(() => JoinDirectGuestAsync(options, inviteCode)).GetAwaiter().GetResult();

    /// <summary>
    /// Joins a friend's Direct room.
    /// </summary>
    /// <param name="options">Connection settings.</param>
    /// <param name="inviteCode">The room's invite code.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The joined seat. Dispose it when done.</returns>
    /// <exception cref="RelayException">The server refused the join, for example <c>INVALID_TOKEN</c>. Match on <see cref="RelayException.ErrorCode"/>.</exception>
    /// <exception cref="System.ArgumentException">The token or code is empty, or the endpoint scheme is not supported.</exception>
    /// <exception cref="System.ArgumentNullException"><paramref name="options"/> or the token or code is null.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException">A limit in the options is invalid.</exception>
    /// <exception cref="System.TimeoutException">Connecting or joining took longer than <see cref="RelayOptions.RequestTimeout"/>.</exception>
    /// <exception cref="System.IO.IOException">The connection failed or was closed.</exception>
    /// <exception cref="System.Net.Sockets.SocketException">The server could not be reached over TCP or KCP.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The server could not be reached over WebSocket.</exception>
    /// <exception cref="System.Security.Authentication.AuthenticationException">The TLS handshake failed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server does not speak the expected protocol.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>.</exception>
    public static Task<RelayClient> JoinDirectGuestAsync(RelayOptions options, string inviteCode,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(inviteCode))
            throw new ArgumentException("A non-empty value is required.", nameof(inviteCode));
        return ConnectAsync(options, RelayOpcode.JoinDirectGuest, new { inviteCode }, cancellationToken);
    }

    /// <inheritdoc cref="ReconnectAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public static RelayClient Reconnect(RelayOptions options, string reconnectToken) =>
        Task.Run(() => ReconnectAsync(options, reconnectToken)).GetAwaiter().GetResult();

    /// <summary>
    /// Takes back a reserved seat with the latest reconnect token, after a drop or, during a match, after <see cref="Leave"/>. <c>INVALID_TOKEN</c> means the seat is gone, or that the server has not noticed the drop yet, so after a drop retry every few seconds for about a minute.
    /// </summary>
    /// <param name="options">Connection settings.</param>
    /// <param name="reconnectToken"><see cref="Room.RoomState.ReconnectToken"/> of the old seat.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The joined seat. Dispose it when done.</returns>
    /// <exception cref="RelayException">The server refused the join, for example <c>INVALID_TOKEN</c>. Match on <see cref="RelayException.ErrorCode"/>.</exception>
    /// <exception cref="System.ArgumentException">The token or code is empty, or the endpoint scheme is not supported.</exception>
    /// <exception cref="System.ArgumentNullException"><paramref name="options"/> or the token or code is null.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException">A limit in the options is invalid.</exception>
    /// <exception cref="System.TimeoutException">Connecting or joining took longer than <see cref="RelayOptions.RequestTimeout"/>.</exception>
    /// <exception cref="System.IO.IOException">The connection failed or was closed.</exception>
    /// <exception cref="System.Net.Sockets.SocketException">The server could not be reached over TCP or KCP.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The server could not be reached over WebSocket.</exception>
    /// <exception cref="System.Security.Authentication.AuthenticationException">The TLS handshake failed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server does not speak the expected protocol.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>.</exception>
    public static Task<RelayClient> ReconnectAsync(RelayOptions options, string reconnectToken,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(reconnectToken))
            throw new ArgumentException("A non-empty value is required.", nameof(reconnectToken));
        return ConnectAsync(options, RelayOpcode.Reconnect, new { reconnectToken }, cancellationToken);
    }

    private static async Task<RelayClient> ConnectAsync(RelayOptions options, RelayOpcode opcode,
        object credentials, CancellationToken cancellationToken)
    {
        var connection = new RelayConnection(options);
        try
        {
            await connection.OpenAsync(opcode, credentials, cancellationToken).ConfigureAwait(false);
            return new RelayClient(connection);
        }
        catch
        {
            await connection.DisposeAsync().ConfigureAwait(false);
            throw;
        }
    }

    #endregion

    #region Latency

    /// <inheritdoc cref="PingAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public TimeSpan Ping() =>
        Task.Run(() => PingAsync()).GetAwaiter().GetResult();

    /// <summary>
    /// Measures the round-trip time to the relay. Counts against the rate limit.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="System.TimeoutException">No pong arrived in time.</exception>
    /// <exception cref="RelayClosedException">The connection dropped.</exception>
    /// <exception cref="System.IO.IOException">The connection is already closed.</exception>
    /// <exception cref="System.OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
    public Task<TimeSpan> PingAsync(CancellationToken cancellationToken = default) =>
        connection.PingAsync(cancellationToken);

    #endregion

    #region Disposal

    /// <inheritdoc cref="LeaveAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Leave() =>
        Task.Run(() => LeaveAsync()).GetAwaiter().GetResult();

    /// <summary>
    /// Leaves the room with close code 1000. Before the match starts this frees the seat. During a match the seat is kept until the room closes, so keep <see cref="Room.RoomState.ReconnectToken"/> to rejoin later. Network failures while closing are ignored.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="System.OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
    public Task LeaveAsync(CancellationToken cancellationToken = default) =>
        connection.CloseAsync(RelayCloseCode.Normal, cancellationToken);

    /// <summary>
    /// Disconnects but keeps the seat reserved for a reconnect, for a grace period before the match and until
    /// the room closes during it. Use <see cref="Leave"/> to give up a seat in the lobby.
    /// </summary>
    public void Dispose() =>
        Task.Run(async () => await DisposeAsync()).GetAwaiter().GetResult();

    /// <summary>
    /// Disconnects but keeps the seat reserved for a reconnect, for a grace period before the match and until the room closes during it. Use <see cref="LeaveAsync"/> to give up a seat in the lobby.
    /// </summary>
    public ValueTask DisposeAsync() => connection.DisposeAsync();

    #endregion
}
