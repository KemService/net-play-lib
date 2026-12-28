using System.Net;
using NetPlayLib.AccountService.Session;

namespace NetPlayLib.AccountService.Profile;

/// <summary>
/// The signed-in player's profile. Get it from <see cref="User.Profile"/>.
/// </summary>
public sealed partial class ProfileClient
{
    #region Fields

    private const string AvatarPath = "api/v1/me/avatar";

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

    #region Avatar

    /// <inheritdoc cref="GetAvatarAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public byte[]? GetAvatar() =>
        Task.Run(() => GetAvatarAsync()).GetAwaiter().GetResult();

    /// <summary>
    /// Downloads the avatar. Keep it in memory and call this again only after the avatar changes.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>A JPEG file of at most 256×256 pixels, not always square, or null when the player has no avatar.</returns>
    /// <exception cref="AccountException">The server rejected the request, or sign-in is required again (<c>INVALID_TOKEN</c>). Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="Newtonsoft.Json.JsonException">The response could not be read.</exception>
    public async Task<byte[]?> GetAvatarAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await session.GetImageAsync(AvatarPath, cancellationToken).ConfigureAwait(false);
        }
        catch (AccountException error) when (error is
            { StatusCode: HttpStatusCode.NotFound, ErrorCode: "NOT_FOUND" })
        {
            return null;
        }
    }

    /// <inheritdoc cref="SetAvatarAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void SetAvatar(byte[] image) =>
        Task.Run(() => SetAvatarAsync(image)).GetAwaiter().GetResult();

    /// <summary>
    /// Uploads an avatar, replacing the current one. The server shrinks it to fit within 256×256 pixels, keeps its
    /// proportions and stores it as JPEG. It ignores EXIF orientation, so rotate photos upright first.
    /// </summary>
    /// <remarks>The server allows 20 uploads per hour, rejected images included.</remarks>
    /// <param name="image">The bytes of a JPEG or PNG file, at most 2 MB and 2048×2048 pixels.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="System.ArgumentNullException"><paramref name="image"/> is null.</exception>
    /// <exception cref="AccountException">The server rejected the request, or sign-in is required again (<c>INVALID_TOKEN</c>). Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="Newtonsoft.Json.JsonException">The response could not be read.</exception>
    public Task SetAvatarAsync(byte[] image, CancellationToken cancellationToken = default)
    {
        if (image is null)
            throw new ArgumentNullException(nameof(image));
        return session.SendAsync(HttpMethod.Put, AvatarPath, image, cancellationToken);
    }

    /// <inheritdoc cref="RemoveAvatarAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void RemoveAvatar() =>
        Task.Run(() => RemoveAvatarAsync()).GetAwaiter().GetResult();

    /// <summary>
    /// Removes the avatar. It also succeeds when there is none.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="AccountException">The server rejected the request, or sign-in is required again (<c>INVALID_TOKEN</c>). Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="Newtonsoft.Json.JsonException">The response could not be read.</exception>
    public Task RemoveAvatarAsync(CancellationToken cancellationToken = default) =>
        session.SendAsync(HttpMethod.Delete, AvatarPath, null, cancellationToken);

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

