using NetPlayLib.AccountService.Session;

namespace NetPlayLib.AccountService.Identity;

public partial class IdentityClient
{
    #region Identities

    /// <inheritdoc cref="TryGetAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult<IdentityInfo> TryGet() =>
        Task.Run(() => TryGetAsync()).GetAwaiter().GetResult();

    /// <summary><see cref="GetAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult<IdentityInfo>> TryGetAsync(CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => GetAsync(cancellationToken));

    /// <inheritdoc cref="TryLinkAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryLink(string provider, string token, string? currentPassword = null) =>
        Task.Run(() => TryLinkAsync(provider, token, currentPassword)).GetAwaiter().GetResult();

    /// <summary><see cref="LinkAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryLinkAsync(string provider, string token, string? currentPassword = null,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => LinkAsync(provider, token, currentPassword, cancellationToken));

    /// <inheritdoc cref="TryUnlinkAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryUnlink(string provider, string? currentPassword = null) =>
        Task.Run(() => TryUnlinkAsync(provider, currentPassword)).GetAwaiter().GetResult();

    /// <summary><see cref="UnlinkAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryUnlinkAsync(string provider, string? currentPassword = null,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => UnlinkAsync(provider, currentPassword, cancellationToken));

    #endregion
}
