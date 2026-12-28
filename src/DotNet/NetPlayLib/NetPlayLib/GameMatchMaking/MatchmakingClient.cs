using NetPlayLib.GameMatchMaking.Connection;
using NetPlayLib.GameMatchMaking.Custom;
using NetPlayLib.GameMatchMaking.Protocol;
using NetPlayLib.GameMatchMaking.Solo;
using NetPlayLib.GameMatchMaking.Team;

namespace NetPlayLib.GameMatchMaking;

/// <summary>
/// One Matchmaking connection. Read <see cref="ReadEventsAsync"/> for as long as it is open: results such as <see cref="MatchFound"/> arrive there. Dispose it when done.
/// </summary>
public sealed partial class MatchmakingClient : IDisposable, IAsyncDisposable
{
    #region Fields

    private readonly MatchmakingConnection connection;

    /// <summary>
    /// Solo Match: queue alone.
    /// </summary>
    public SoloMatchClient Solo { get; }
    /// <summary>
    /// Team Match: queue as a team.
    /// </summary>
    public TeamMatchClient Team { get; }
    /// <summary>
    /// Custom Match: rooms that players create and join.
    /// </summary>
    public CustomMatchClient Custom { get; }
    /// <summary>
    /// The user ID that Matchmaking authenticated.
    /// </summary>
    public string UserId => connection.UserId;

    #endregion

    #region Constructors

    private MatchmakingClient(MatchmakingConnection connection)
    {
        this.connection = connection;
        Solo = new SoloMatchClient(connection);
        Team = new TeamMatchClient(connection);
        Custom = new CustomMatchClient(connection);
    }

    #endregion

    #region Games

    /// <inheritdoc cref="ListGamesAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public IReadOnlyList<MatchmakingGame> ListGames() =>
        Task.Run(() => ListGamesAsync()).GetAwaiter().GetResult();

    /// <summary>
    /// Lists the games that are enabled.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="MatchmakingException">The server rejected the command. Match on <see cref="MatchmakingException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="MatchmakingOptions.RequestTimeout"/>, or the server stopped responding.</exception>
    /// <exception cref="System.IO.IOException">The connection is closed.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The network connection failed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>. Canceling during a send closes the connection.</exception>
    public async Task<IReadOnlyList<MatchmakingGame>> ListGamesAsync(CancellationToken cancellationToken = default)
    {
        var data = await connection.CommandAsync(MatchmakingOpcode.ListGames, new { }, cancellationToken)
            .ConfigureAwait(false);
        return MatchmakingFrameCodec.Read<MatchmakingGameList>(data).Items;
    }

    #endregion

    #region Events

    /// <summary>
    /// Reads events in wire order until the connection ends. Use a single consumer per connection. It completes normally after you dispose the client.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="System.IO.IOException">The server closed the connection, or the events were not read fast enough.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The network connection failed.</exception>
    /// <exception cref="System.TimeoutException">The server stopped responding.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
    public IAsyncEnumerable<MatchmakingEvent> ReadEventsAsync(CancellationToken cancellationToken = default) =>
        connection.ReadEventsAsync(cancellationToken);

    /// <inheritdoc cref="ReadEventsAsync"/>
    /// <remarks>Blocks the calling thread whenever the next event is unavailable.</remarks>
    public IEnumerable<MatchmakingEvent> ReadEvents()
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

    #region Connection

    /// <inheritdoc cref="ConnectAnonymouslyAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public static MatchmakingClient ConnectAnonymously(MatchmakingOptions options) =>
        Task.Run(() => ConnectAnonymouslyAsync(options)).GetAwaiter().GetResult();

    /// <summary>
    /// Connects without an account. Use <see cref="User.ConnectMatchmakingAsync"/> to connect as a signed-in user.
    /// </summary>
    /// <param name="options">Connection settings.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>A connected client. Dispose it when done.</returns>
    /// <exception cref="MatchmakingException">The server refused the sign-in. Match on <see cref="MatchmakingException.ErrorCode"/>.</exception>
    /// <exception cref="System.ArgumentException">The endpoint in the options is not an absolute ws or wss URL.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException">A limit in the options is invalid.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The server could not be reached.</exception>
    /// <exception cref="System.TimeoutException">The sign-in got no response within <see cref="MatchmakingOptions.RequestTimeout"/>.</exception>
    /// <exception cref="System.IO.IOException">The server closed the connection.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server does not speak the expected protocol.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>.</exception>
    public static Task<MatchmakingClient> ConnectAnonymouslyAsync(MatchmakingOptions options,
        CancellationToken cancellationToken = default) =>
        ConnectAsync(options, null, cancellationToken);

    internal static async Task<MatchmakingClient> ConnectAsync(MatchmakingOptions options,
        string? accessToken, CancellationToken cancellationToken)
    {
        var connection = new MatchmakingConnection(options);
        try
        {
            await connection.OpenAsync(accessToken, cancellationToken).ConfigureAwait(false);
            return new MatchmakingClient(connection);
        }
        catch
        {
            await connection.DisposeAsync().ConfigureAwait(false);
            throw;
        }
    }

    #endregion

    #region Disposal

    /// <summary>
    /// Closes the connection. Pending commands fail with <see cref="IOException"/>.
    /// </summary>
    public void Dispose() =>
        Task.Run(async () => await DisposeAsync()).GetAwaiter().GetResult();

    /// <summary>
    /// Closes the connection. Pending commands fail with <see cref="IOException"/>.
    /// </summary>
    public ValueTask DisposeAsync() => connection.DisposeAsync();

    #endregion
}
