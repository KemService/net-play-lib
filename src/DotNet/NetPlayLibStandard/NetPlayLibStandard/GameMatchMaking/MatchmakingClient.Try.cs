using NetPlayLib.GameMatchMaking.Connection;
using NetPlayLib.GameMatchMaking.Custom;
using NetPlayLib.GameMatchMaking.Protocol;
using NetPlayLib.GameMatchMaking.Solo;
using NetPlayLib.GameMatchMaking.Team;

namespace NetPlayLib.GameMatchMaking;

public partial class MatchmakingClient
{
    #region Games

    /// <inheritdoc cref="TryListGamesAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult<IReadOnlyList<MatchmakingGame>> TryListGames() =>
        Task.Run(() => TryListGamesAsync()).GetAwaiter().GetResult();

    /// <summary><see cref="ListGamesAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult<IReadOnlyList<MatchmakingGame>>> TryListGamesAsync(CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => ListGamesAsync(cancellationToken));

    #endregion

    #region Connection

    /// <inheritdoc cref="TryConnectAnonymouslyAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public static NetPlayResult<MatchmakingClient> TryConnectAnonymously(MatchmakingOptions options) =>
        Task.Run(() => TryConnectAnonymouslyAsync(options)).GetAwaiter().GetResult();

    /// <summary><see cref="ConnectAnonymouslyAsync"/> that reports a failure in the result instead of throwing.</summary>
    public static Task<NetPlayResult<MatchmakingClient>> TryConnectAnonymouslyAsync(MatchmakingOptions options,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => ConnectAnonymouslyAsync(options, cancellationToken));

    #endregion

    #region Events

    /// <inheritdoc cref="TryReadEventsAsync"/>
    /// <remarks>Blocks the calling thread until the events end.</remarks>
    public NetPlayResult TryReadEvents(Action<MatchmakingEvent> handler)
    {
        try
        {
            foreach (var message in ReadEvents())
                handler(message);
            return new NetPlayResult(null);
        }
        catch (Exception error)
        {
            return new NetPlayResult(error);
        }
    }

    /// <summary>
    /// Passes every event to <paramref name="handler"/> until the connection ends, and reports how it ended
    /// instead of throwing. An exception from the handler also ends the reading and is reported.
    /// </summary>
    public async Task<NetPlayResult> TryReadEventsAsync(Func<MatchmakingEvent, Task> handler,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await foreach (var message in ReadEventsAsync(cancellationToken))
                await handler(message);
            return new NetPlayResult(null);
        }
        catch (Exception error)
        {
            return new NetPlayResult(error);
        }
    }

    #endregion
}
