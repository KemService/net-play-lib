namespace NetPlayLib.AccountService.Session;

public partial class SessionClient
{
    #region Sessions

    /// <inheritdoc cref="TryListAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult<IReadOnlyList<SessionInfo>> TryList() =>
        Task.Run(() => TryListAsync()).GetAwaiter().GetResult();

    /// <summary><see cref="ListAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult<IReadOnlyList<SessionInfo>>> TryListAsync(CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => ListAsync(cancellationToken));

    /// <inheritdoc cref="TryRevokeAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryRevoke(Guid sessionId) =>
        Task.Run(() => TryRevokeAsync(sessionId)).GetAwaiter().GetResult();

    /// <summary><see cref="RevokeAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryRevokeAsync(Guid sessionId, CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => RevokeAsync(sessionId, cancellationToken));

    /// <inheritdoc cref="TryRevokeOthersAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryRevokeOthers() =>
        Task.Run(() => TryRevokeOthersAsync()).GetAwaiter().GetResult();

    /// <summary><see cref="RevokeOthersAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryRevokeOthersAsync(CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => RevokeOthersAsync(cancellationToken));

    #endregion
}
