using NetPlayLib.AccountService.Session;

namespace NetPlayLib.AccountService.Profile;

public partial class ProfileClient
{
    #region Profile

    /// <inheritdoc cref="TryGetAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult<ProfileData> TryGet() =>
        Task.Run(() => TryGetAsync()).GetAwaiter().GetResult();

    /// <summary><see cref="GetAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult<ProfileData>> TryGetAsync(CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => GetAsync(cancellationToken));

    /// <inheritdoc cref="TryUpdateAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult<ProfileData> TryUpdate(ProfileUpdate update, string? currentPassword = null) =>
        Task.Run(() => TryUpdateAsync(update, currentPassword)).GetAwaiter().GetResult();

    /// <summary><see cref="UpdateAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult<ProfileData>> TryUpdateAsync(ProfileUpdate update, string? currentPassword = null,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => UpdateAsync(update, currentPassword, cancellationToken));

    #endregion

    #region Avatar

    /// <inheritdoc cref="TryGetAvatarAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult<byte[]?> TryGetAvatar() =>
        Task.Run(() => TryGetAvatarAsync()).GetAwaiter().GetResult();

    /// <summary><see cref="GetAvatarAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult<byte[]?>> TryGetAvatarAsync(CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => GetAvatarAsync(cancellationToken));

    /// <inheritdoc cref="TrySetAvatarAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TrySetAvatar(byte[] image) =>
        Task.Run(() => TrySetAvatarAsync(image)).GetAwaiter().GetResult();

    /// <summary><see cref="SetAvatarAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TrySetAvatarAsync(byte[] image, CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => SetAvatarAsync(image, cancellationToken));

    /// <inheritdoc cref="TryRemoveAvatarAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryRemoveAvatar() =>
        Task.Run(() => TryRemoveAvatarAsync()).GetAwaiter().GetResult();

    /// <summary><see cref="RemoveAvatarAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryRemoveAvatarAsync(CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => RemoveAvatarAsync(cancellationToken));

    #endregion

    #region Email verification

    /// <inheritdoc cref="TryRequestEmailVerificationAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryRequestEmailVerification(string? currentPassword = null) =>
        Task.Run(() => TryRequestEmailVerificationAsync(currentPassword)).GetAwaiter().GetResult();

    /// <summary><see cref="RequestEmailVerificationAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryRequestEmailVerificationAsync(string? currentPassword = null,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => RequestEmailVerificationAsync(currentPassword, cancellationToken));

    /// <inheritdoc cref="TryVerifyEmailAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryVerifyEmail(string code) =>
        Task.Run(() => TryVerifyEmailAsync(code)).GetAwaiter().GetResult();

    /// <summary><see cref="VerifyEmailAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryVerifyEmailAsync(string code, CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => VerifyEmailAsync(code, cancellationToken));

    #endregion
}
