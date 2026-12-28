using AccountSession = NetPlayLib.AccountService.Session.Session;

namespace NetPlayLib.AccountService.Identity;

public sealed class IdentityClient
{
    #region Fields

    private const string Path = "api/v1/auth/identities";
    private readonly AccountSession session;

    #endregion

    #region Constructors

    internal IdentityClient(AccountSession session) => this.session = session;

    #endregion

    #region Identities

    /// <inheritdoc cref="GetAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public IdentityInfo Get() =>
        Task.Run(() => GetAsync()).GetAwaiter().GetResult();

    public async Task<IdentityInfo> GetAsync(CancellationToken cancellationToken = default)
    {
        var response = await session.SendAsync(HttpMethod.Get, Path, null, cancellationToken)
            .ConfigureAwait(false);
        return Client.Read<IdentityInfo>(response);
    }

    /// <inheritdoc cref="LinkAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Link(string provider, string token, string? currentPassword = null) =>
        Task.Run(() => LinkAsync(provider, token, currentPassword)).GetAwaiter().GetResult();

    public Task LinkAsync(string provider, string token, string? currentPassword = null,
        CancellationToken cancellationToken = default)
    {
        object body = currentPassword is null ? new { provider, token } : new { provider, token, currentPassword };
        return session.LinkIdentityAsync(Path, body, cancellationToken);
    }

    /// <inheritdoc cref="UnlinkAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Unlink(string provider, string? currentPassword = null) =>
        Task.Run(() => UnlinkAsync(provider, currentPassword)).GetAwaiter().GetResult();

    public Task UnlinkAsync(string provider, string? currentPassword = null,
        CancellationToken cancellationToken = default)
    {
        object body = currentPassword is null ? new { provider } : new { provider, currentPassword };
        return session.SendAsync(HttpMethod.Delete, Path, body, cancellationToken);
    }

    #endregion
}
