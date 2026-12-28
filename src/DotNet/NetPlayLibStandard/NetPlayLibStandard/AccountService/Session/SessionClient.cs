namespace NetPlayLib.AccountService.Session;

public sealed partial class SessionClient
{
    #region Fields

    internal const string Path = "api/v1/auth/sessions";
    private readonly AccountSession session;

    #endregion

    #region Constructors

    internal SessionClient(AccountSession session) => this.session = session;

    #endregion

    #region Sessions

    /// <inheritdoc cref="ListAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public IReadOnlyList<SessionInfo> List() =>
        Task.Run(() => ListAsync()).GetAwaiter().GetResult();

    public async Task<IReadOnlyList<SessionInfo>> ListAsync(CancellationToken cancellationToken = default)
    {
        var response = await session.SendAsync(HttpMethod.Get, Path, null, cancellationToken)
            .ConfigureAwait(false);
        return AccountClient.Read<SessionInfo[]>(response);
    }

    /// <inheritdoc cref="RevokeAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Revoke(Guid sessionId) =>
        Task.Run(() => RevokeAsync(sessionId)).GetAwaiter().GetResult();

    public Task RevokeAsync(Guid sessionId, CancellationToken cancellationToken = default) =>
        session.RevokeAsync(sessionId, cancellationToken);

    /// <inheritdoc cref="RevokeOthersAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void RevokeOthers() =>
        Task.Run(() => RevokeOthersAsync()).GetAwaiter().GetResult();

    public Task RevokeOthersAsync(CancellationToken cancellationToken = default) =>
        session.SendAsync(HttpMethod.Delete, Path, null, cancellationToken);

    #endregion
}
