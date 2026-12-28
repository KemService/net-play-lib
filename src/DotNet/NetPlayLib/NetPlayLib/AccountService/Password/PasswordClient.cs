using NetPlayLib.AccountService.Session;

namespace NetPlayLib.AccountService.Password;

/// <summary>
/// Password management. Get it from <see cref="User.Password"/>.
/// </summary>
public sealed partial class PasswordClient
{
    #region Fields

    private readonly AccountSession session;

    #endregion

    #region Constructors

    internal PasswordClient(AccountSession session) => this.session = session;

    #endregion

    #region Password

    /// <inheritdoc cref="ChangeAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Change(string currentPassword, string newPassword) =>
        Task.Run(() => ChangeAsync(currentPassword, newPassword)).GetAwaiter().GetResult();

    /// <summary>
    /// Changes the password.
    /// </summary>
    /// <param name="currentPassword">The current password.</param>
    /// <param name="newPassword">The new password.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="AccountException">The server rejected the request, or sign-in is required again (<c>INVALID_TOKEN</c>). Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="System.Text.Json.JsonException">The response could not be read.</exception>
    public Task ChangeAsync(string currentPassword, string newPassword,
        CancellationToken cancellationToken = default) =>
        session.SendAsync(HttpMethod.Post, "api/v1/auth/password", new { currentPassword, newPassword },
            cancellationToken);

    /// <inheritdoc cref="SetAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Set(string newPassword) =>
        Task.Run(() => SetAsync(newPassword)).GetAwaiter().GetResult();

    /// <summary>
    /// Sets a password on an account that has none.
    /// </summary>
    /// <param name="newPassword">The new password.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="AccountException">The server rejected the request, or sign-in is required again (<c>INVALID_TOKEN</c>). Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="System.Text.Json.JsonException">The response could not be read.</exception>
    public Task SetAsync(string newPassword, CancellationToken cancellationToken = default) =>
        session.SetPasswordAsync(newPassword, null, guestOnly: false, cancellationToken);

    #endregion
}
