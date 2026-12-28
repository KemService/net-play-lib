using NetPlayLib.GameMatchMaking.Connection;
using NetPlayLib.GameMatchMaking.Custom;
using NetPlayLib.GameMatchMaking.Protocol;
using NetPlayLib.GameMatchMaking.Solo;
using NetPlayLib.GameMatchMaking.Team;

namespace NetPlayLib.GameMatchMaking;

public sealed partial class MatchmakingClient : IDisposable, IAsyncDisposable
{
    #region Fields

    private readonly MatchmakingConnection connection;

    public SoloMatchClient Solo { get; }
    public TeamMatchClient Team { get; }
    public CustomMatchClient Custom { get; }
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

    /// <summary>Lists the games that are enabled.</summary>
    public async Task<IReadOnlyList<MatchmakingGame>> ListGamesAsync(CancellationToken cancellationToken = default)
    {
        var data = await connection.CommandAsync(MatchmakingOpcode.ListGames, new { }, cancellationToken)
            .ConfigureAwait(false);
        return MatchmakingFrameCodec.Read<MatchmakingGameList>(data).Items;
    }

    #endregion

    #region Events

    /// <summary>Reads events in wire order. Use a single consumer per connection.</summary>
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

    public void Dispose() =>
        Task.Run(async () => await DisposeAsync()).GetAwaiter().GetResult();

    public ValueTask DisposeAsync() => connection.DisposeAsync();

    #endregion
}
