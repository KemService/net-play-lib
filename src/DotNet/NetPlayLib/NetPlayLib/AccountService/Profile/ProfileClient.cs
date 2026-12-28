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

    public async Task<ProfileData> UpdateAsync(ProfileUpdate update, string? currentPassword = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(update);
        var body = new Dictionary<string, string>();
        if (update.DisplayName is not null)
            body.Add("display_name", update.DisplayName);
        if (update.Email is not null)
            body.Add("email", update.Email);
        if (currentPassword is not null)
            body.Add("current_password", currentPassword);

        var response = await session.SendAsync(HttpMethod.Patch, "api/v1/me", body, cancellationToken)
            .ConfigureAwait(false);
        return Client.Read<ProfileData>(response);
    }

    public Task RequestEmailVerificationAsync(string? currentPassword = null,
        CancellationToken cancellationToken = default)
    {
        object body = currentPassword is null ? new { } : new { currentPassword };
        return session.SendAsync(HttpMethod.Post, "api/v1/me/email/verification", body, cancellationToken);
    }

    public Task VerifyEmailAsync(string code, CancellationToken cancellationToken = default) =>
        session.SendAsync(HttpMethod.Post, "api/v1/me/email/verify", new { code }, cancellationToken);
}

