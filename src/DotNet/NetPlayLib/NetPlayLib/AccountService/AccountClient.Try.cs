using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using NetPlayLib.AccountService.Session;
using NetPlayLib.Utils;

namespace NetPlayLib.AccountService;

public partial class AccountClient
{
    #region Sign in

    /// <inheritdoc cref="TryLoginAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult<User> TryLogin(string userName, string password) =>
        Task.Run(() => TryLoginAsync(userName, password)).GetAwaiter().GetResult();

    /// <summary><see cref="LoginAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult<User>> TryLoginAsync(string userName, string password,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => LoginAsync(userName, password, cancellationToken));

    /// <inheritdoc cref="TryRegisterAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult<User> TryRegister(string userName, string password, string? displayName = null,
        string? email = null) =>
        Task.Run(() => TryRegisterAsync(userName, password, displayName, email)).GetAwaiter().GetResult();

    /// <summary><see cref="RegisterAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult<User>> TryRegisterAsync(string userName, string password,
        string? displayName = null, string? email = null, CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => RegisterAsync(userName, password, displayName, email, cancellationToken));

    /// <inheritdoc cref="TryRegisterGuestAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult<User> TryRegisterGuest(string? displayName = null) =>
        Task.Run(() => TryRegisterGuestAsync(displayName)).GetAwaiter().GetResult();

    /// <summary><see cref="RegisterGuestAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult<User>> TryRegisterGuestAsync(string? displayName = null,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => RegisterGuestAsync(displayName, cancellationToken));

    /// <inheritdoc cref="TryLoginGuestAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult<User> TryLoginGuest(SavedSession saved) =>
        Task.Run(() => TryLoginGuestAsync(saved)).GetAwaiter().GetResult();

    /// <summary><see cref="LoginGuestAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult<User>> TryLoginGuestAsync(SavedSession saved,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => LoginGuestAsync(saved, cancellationToken));

    /// <inheritdoc cref="TryLoginSocialAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult<(User User, bool Created)> TryLoginSocial(string provider, string token,
        string? displayName = null) =>
        Task.Run(() => TryLoginSocialAsync(provider, token, displayName)).GetAwaiter().GetResult();

    /// <summary><see cref="LoginSocialAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult<(User User, bool Created)>> TryLoginSocialAsync(string provider, string token,
        string? displayName = null, CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => LoginSocialAsync(provider, token, displayName, cancellationToken));

    #endregion

    #region Password reset

    /// <inheritdoc cref="TryRequestPasswordResetAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryRequestPasswordReset(string email) =>
        Task.Run(() => TryRequestPasswordResetAsync(email)).GetAwaiter().GetResult();

    /// <summary><see cref="RequestPasswordResetAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryRequestPasswordResetAsync(string email,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => RequestPasswordResetAsync(email, cancellationToken));

    /// <inheritdoc cref="TryResetPasswordAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryResetPassword(string email, string code, string newPassword) =>
        Task.Run(() => TryResetPasswordAsync(email, code, newPassword)).GetAwaiter().GetResult();

    /// <summary><see cref="ResetPasswordAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryResetPasswordAsync(string email, string code, string newPassword,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => ResetPasswordAsync(email, code, newPassword, cancellationToken));

    #endregion

    #region Health

    /// <inheritdoc cref="TryCheckHealthAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult<string> TryCheckHealth() =>
        Task.Run(() => TryCheckHealthAsync()).GetAwaiter().GetResult();

    /// <summary><see cref="CheckHealthAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult<string>> TryCheckHealthAsync(CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => CheckHealthAsync(cancellationToken));

    #endregion

    #region Session restore

    /// <inheritdoc cref="TryContinueSessionAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public static NetPlayResult<User?> TryContinueSession(ISessionStore sessionStore,
        HttpClient? httpClient = null) =>
        Task.Run(() => TryContinueSessionAsync(sessionStore, httpClient: httpClient)).GetAwaiter().GetResult();

    /// <summary><see cref="ContinueSessionAsync"/> that reports a failure in the result instead of throwing.</summary>
    public static Task<NetPlayResult<User?>> TryContinueSessionAsync(ISessionStore sessionStore,
        CancellationToken cancellationToken = default, HttpClient? httpClient = null) =>
        NetPlayResult.RunAsync(() => ContinueSessionAsync(sessionStore, cancellationToken, httpClient));

    #endregion
}
