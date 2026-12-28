namespace NetPlayLib.AccountService.Session;

public sealed class SessionClient
{
    internal const string Path = "api/v1/auth/sessions";
    private readonly Session session;

    internal SessionClient(Session session) => this.session = session;

    public async Task<IReadOnlyList<SessionInfo>> ListAsync(CancellationToken cancellationToken = default)
    {
        var response = await session.SendAsync(HttpMethod.Get, Path, null, cancellationToken)
            .ConfigureAwait(false);
        return Client.Read<SessionInfo[]>(response);
    }

    public Task RevokeAsync(Guid sessionId, CancellationToken cancellationToken = default) =>
        session.RevokeAsync(sessionId, cancellationToken);

    public Task RevokeOthersAsync(CancellationToken cancellationToken = default) =>
        session.SendAsync(HttpMethod.Delete, Path, null, cancellationToken);
}
