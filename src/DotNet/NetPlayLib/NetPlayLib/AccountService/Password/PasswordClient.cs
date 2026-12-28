using AccountSession = NetPlayLib.AccountService.Session.Session;

namespace NetPlayLib.AccountService.Password;

public sealed class PasswordClient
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

    public Task ChangeAsync(string currentPassword, string newPassword,
        CancellationToken cancellationToken = default) =>
        session.SendAsync(HttpMethod.Post, "api/v1/auth/password", new { currentPassword, newPassword },
            cancellationToken);

    /// <inheritdoc cref="SetAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Set(string newPassword) =>
        Task.Run(() => SetAsync(newPassword)).GetAwaiter().GetResult();

    public Task SetAsync(string newPassword, CancellationToken cancellationToken = default) =>
        session.SetPasswordAsync(newPassword, null, guestOnly: false, cancellationToken);

    #endregion
}
