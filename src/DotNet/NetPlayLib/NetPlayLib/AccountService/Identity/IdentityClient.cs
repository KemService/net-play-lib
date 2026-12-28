using AccountSession = NetPlayLib.AccountService.Session.Session;

namespace NetPlayLib.AccountService.Identity;

public sealed class IdentityClient
{
    private const string Path = "api/v1/auth/identities";
    private readonly AccountSession session;

    internal IdentityClient(AccountSession session) => this.session = session;

    public async Task<IdentityInfo> GetAsync(CancellationToken cancellationToken = default)
    {
        var response = await session.SendAsync(HttpMethod.Get, Path, null, cancellationToken)
            .ConfigureAwait(false);
        return Client.Read<IdentityInfo>(response);
    }

    public Task LinkAsync(string provider, string token, string? currentPassword = null,
        CancellationToken cancellationToken = default)
    {
        object body = currentPassword is null ? new { provider, token } : new { provider, token, currentPassword };
        return session.LinkIdentityAsync(Path, body, cancellationToken);
    }

    public Task UnlinkAsync(string provider, string? currentPassword = null,
        CancellationToken cancellationToken = default)
    {
        object body = currentPassword is null ? new { provider } : new { provider, currentPassword };
        return session.SendAsync(HttpMethod.Delete, Path, body, cancellationToken);
    }
}
