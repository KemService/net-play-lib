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
    /// Reads room events and game messages in wire order. Use a single consumer per connection.
    /// Ends with <see cref="RelayClosedException"/> when the server or the network drops the connection.
    /// </summary>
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

    /// <summary>Joins a room that Matchmaking allocated.</summary>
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

    /// <summary>Joins a Direct room as its creator.</summary>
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

    /// <summary>Joins a friend's Direct room.</summary>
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
    /// Takes back a reserved seat with the latest reconnect token, after a drop or, during a match, after
    /// <see cref="Leave"/>. <c>INVALID_TOKEN</c> means the seat is gone, or that the server has not noticed
    /// the drop yet, so after a drop retry every few seconds for about a minute.
    /// </summary>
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

    /// <summary>Measures the round-trip time to the relay. Counts against the rate limit.</summary>
    public Task<TimeSpan> PingAsync(CancellationToken cancellationToken = default) =>
        connection.PingAsync(cancellationToken);

    #endregion

    #region Disposal

    /// <inheritdoc cref="LeaveAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Leave() =>
        Task.Run(() => LeaveAsync()).GetAwaiter().GetResult();

    /// <summary>
    /// Leaves the room with close code 1000. Before the match starts this frees the seat. During a match the
    /// seat is kept until the room closes, so keep <see cref="RoomState.ReconnectToken"/> to rejoin later.
    /// </summary>
    public Task LeaveAsync(CancellationToken cancellationToken = default) =>
        connection.CloseAsync(RelayCloseCode.Normal, cancellationToken);

    /// <summary>
    /// Disconnects but keeps the seat reserved for a reconnect, for a grace period before the match and until
    /// the room closes during it. Use <see cref="Leave"/> to give up a seat in the lobby.
    /// </summary>
    public void Dispose() =>
        Task.Run(async () => await DisposeAsync()).GetAwaiter().GetResult();

    /// <inheritdoc cref="Dispose"/>
    public ValueTask DisposeAsync() => connection.DisposeAsync();

    #endregion
}
