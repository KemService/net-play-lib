using NetPlayLib.AccountService.Session;

namespace NetPlayLib.AccountService.Password;

public partial class PasswordClient
{
    #region Password

    /// <inheritdoc cref="TryChangeAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryChange(string currentPassword, string newPassword) =>
        Task.Run(() => TryChangeAsync(currentPassword, newPassword)).GetAwaiter().GetResult();

    /// <summary><see cref="ChangeAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryChangeAsync(string currentPassword, string newPassword,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => ChangeAsync(currentPassword, newPassword, cancellationToken));

    /// <inheritdoc cref="TrySetAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TrySet(string newPassword) =>
        Task.Run(() => TrySetAsync(newPassword)).GetAwaiter().GetResult();

    /// <summary><see cref="SetAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TrySetAsync(string newPassword, CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => SetAsync(newPassword, cancellationToken));

    #endregion
}
