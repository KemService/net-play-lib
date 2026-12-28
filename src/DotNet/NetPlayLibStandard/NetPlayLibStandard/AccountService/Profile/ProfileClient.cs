using NetPlayLib.AccountService.Session;

namespace NetPlayLib.AccountService.Profile;

/// <summary>
/// The signed-in player's profile. Get it from <see cref="User.Profile"/>.
/// </summary>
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

    /// <summary>
    /// Reads the profile.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="AccountException">The server rejected the request, or sign-in is required again (<c>INVALID_TOKEN</c>). Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="Newtonsoft.Json.JsonException">The response could not be read.</exception>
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

    /// <summary>
    /// Changes the display name or email. Only the values set in <paramref name="update"/> are changed.
    /// </summary>
    /// <param name="update">The values to change.</param>
    /// <param name="currentPassword">The account password, when the server asks for it.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The updated profile.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="update"/> is null.</exception>
    /// <exception cref="AccountException">The server rejected the request, or sign-in is required again (<c>INVALID_TOKEN</c>). Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="Newtonsoft.Json.JsonException">The response could not be read.</exception>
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

    /// <summary>
    /// Asks the server to email a verification code.
    /// </summary>
    /// <param name="currentPassword">The account password, when the server asks for it.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="AccountException">The server rejected the request, or sign-in is required again (<c>INVALID_TOKEN</c>). Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="Newtonsoft.Json.JsonException">The response could not be read.</exception>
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

    /// <summary>
    /// Verifies the email address with the emailed code.
    /// </summary>
    /// <param name="code">The emailed code.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="AccountException">The server rejected the request, or sign-in is required again (<c>INVALID_TOKEN</c>). Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="Newtonsoft.Json.JsonException">The response could not be read.</exception>
    public Task VerifyEmailAsync(string code, CancellationToken cancellationToken = default) =>
        session.SendAsync(HttpMethod.Post, "api/v1/me/email/verify", new { code }, cancellationToken);

    #endregion
}

