using NetPlayLib.AccountService.Session;

namespace NetPlayLib.AccountService.Bans;

public partial class BanClient
{
    #region Bans

    /// <inheritdoc cref="TryListAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult<BanList> TryList() =>
        Task.Run(() => TryListAsync()).GetAwaiter().GetResult();

    /// <summary><see cref="ListAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult<BanList>> TryListAsync(CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => ListAsync(cancellationToken));

    /// <inheritdoc cref="TryGetStatusAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult<BanStatus> TryGetStatus(string? gameCode = null) =>
        Task.Run(() => TryGetStatusAsync(gameCode)).GetAwaiter().GetResult();

    /// <summary><see cref="GetStatusAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult<BanStatus>> TryGetStatusAsync(string? gameCode = null,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => GetStatusAsync(gameCode, cancellationToken));

    #endregion
}
