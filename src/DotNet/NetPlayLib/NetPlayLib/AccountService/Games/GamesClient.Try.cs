using NetPlayLib.AccountService.Session;

namespace NetPlayLib.AccountService.Games;

public partial class GamesClient
{
    #region Games

    /// <inheritdoc cref="TryListAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult<IReadOnlyList<GameInfo>> TryList() =>
        Task.Run(() => TryListAsync()).GetAwaiter().GetResult();

    /// <summary><see cref="ListAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult<IReadOnlyList<GameInfo>>> TryListAsync(CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => ListAsync(cancellationToken));

    #endregion

    #region Played games

    /// <inheritdoc cref="TryListPlayedAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult<IReadOnlyList<PlayedGame>> TryListPlayed() =>
        Task.Run(() => TryListPlayedAsync()).GetAwaiter().GetResult();

    /// <summary><see cref="ListPlayedAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult<IReadOnlyList<PlayedGame>>> TryListPlayedAsync(CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => ListPlayedAsync(cancellationToken));

    /// <inheritdoc cref="TryHasPlayedAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult<bool> TryHasPlayed(string gameCode) =>
        Task.Run(() => TryHasPlayedAsync(gameCode)).GetAwaiter().GetResult();

    /// <summary><see cref="HasPlayedAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult<bool>> TryHasPlayedAsync(string gameCode,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => HasPlayedAsync(gameCode, cancellationToken));

    #endregion
}
