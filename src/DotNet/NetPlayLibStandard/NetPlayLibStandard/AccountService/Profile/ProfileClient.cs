using NetPlayLib.AccountService.Session;

namespace NetPlayLib.AccountService.Profile;

public sealed partial class ProfileClient
{
    #region Fields

    private readonly AccountSession session;

    #endregion

    #region Constructors

    internal ProfileClient(AccountSession session) => this.session = session;

    #endregion

    #region Profile

    /// <inheritdoc cref="GetAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public ProfileData Get() =>
        Task.Run(() => GetAsync()).GetAwaiter().GetResult();

    public async Task<ProfileData> GetAsync(CancellationToken cancellationToken = default)
    {
        var response = await session.SendAsync(HttpMethod.Get, "api/v1/me", null, cancellationToken)
            .ConfigureAwait(false);
        return AccountClient.Read<ProfileData>(response);
    }

    /// <inheritdoc cref="UpdateAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public ProfileData Update(ProfileUpdate update, string? currentPassword = null) =>
        Task.Run(() => UpdateAsync(update, currentPassword)).GetAwaiter().GetResult();

    public async Task<ProfileData> UpdateAsync(ProfileUpdate update, string? currentPassword = null,
        CancellationToken cancellationToken = default)
    {
        if (update is null)
            throw new ArgumentNullException(nameof(update));
        var body = new Dictionary<string, string>();
        if (update.DisplayName is not null)
            body.Add("display_name", update.DisplayName);
        if (update.Email is not null)
            body.Add("email", update.Email);
        if (currentPassword is not null)
            body.Add("current_password", currentPassword);

        var response = await session.SendAsync(HttpMethod.Patch, "api/v1/me", body, cancellationToken)
            .ConfigureAwait(false);
        return AccountClient.Read<ProfileData>(response);
    }

    #endregion

    #region Email verification

    /// <inheritdoc cref="RequestEmailVerificationAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void RequestEmailVerification(string? currentPassword = null) =>
        Task.Run(() => RequestEmailVerificationAsync(currentPassword)).GetAwaiter().GetResult();

    public Task RequestEmailVerificationAsync(string? currentPassword = null,
        CancellationToken cancellationToken = default)
    {
        object body = currentPassword is null ? new { } : new { currentPassword };
        return session.SendAsync(HttpMethod.Post, "api/v1/me/email/verification", body, cancellationToken);
    }

    /// <inheritdoc cref="VerifyEmailAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void VerifyEmail(string code) =>
        Task.Run(() => VerifyEmailAsync(code)).GetAwaiter().GetResult();

    public Task VerifyEmailAsync(string code, CancellationToken cancellationToken = default) =>
        session.SendAsync(HttpMethod.Post, "api/v1/me/email/verify", new { code }, cancellationToken);

    #endregion
}

