using AccountSession = NetPlayLib.AccountService.Session.Session;

namespace NetPlayLib.AccountService.Password;

public sealed class PasswordClient
{
    private readonly AccountSession session;

    internal PasswordClient(AccountSession session) => this.session = session;

    public Task ChangeAsync(string currentPassword, string newPassword,
        CancellationToken cancellationToken = default) =>
        session.SendAsync(HttpMethod.Post, "api/v1/auth/password", new { currentPassword, newPassword },
            cancellationToken);

    public Task SetAsync(string newPassword, CancellationToken cancellationToken = default) =>
        session.SetPasswordAsync(newPassword, null, guestOnly: false, cancellationToken);
}
