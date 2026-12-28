using AccountSession = NetPlayLib.AccountService.Session.Session;

namespace NetPlayLib.AccountService.Profile;

public sealed class ProfileClient
{
    private readonly AccountSession session;

    internal ProfileClient(AccountSession session) => this.session = session;

    public async Task<ProfileData> GetAsync(CancellationToken cancellationToken = default)
    {
        var response = await session.SendAsync(HttpMethod.Get, "api/v1/me", null, cancellationToken)
            .ConfigureAwait(false);
        return Client.Read<ProfileData>(response);
    }
}

