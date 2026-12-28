using NetPlayLib.AccountService;
using NetPlayLib.AccountService.Bans;
using NetPlayLib.AccountService.GameData;
using NetPlayLib.AccountService.Games;
using NetPlayLib.AccountService.Identity;
using NetPlayLib.AccountService.Password;
using NetPlayLib.AccountService.Profile;
using NetPlayLib.AccountService.Session;
using NetPlayLib.GameMatchMaking;

namespace NetPlayLib;

public partial class User
{
    #region Matchmaking

    /// <inheritdoc cref="TryConnectMatchmakingAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult<MatchmakingClient> TryConnectMatchmaking(MatchmakingOptions options) =>
        Task.Run(() => TryConnectMatchmakingAsync(options)).GetAwaiter().GetResult();

    /// <summary><see cref="ConnectMatchmakingAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult<MatchmakingClient>> TryConnectMatchmakingAsync(MatchmakingOptions options,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => ConnectMatchmakingAsync(options, cancellationToken));

    #endregion

    #region Account

    /// <inheritdoc cref="TryLogoutAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryLogout() =>
        Task.Run(() => TryLogoutAsync()).GetAwaiter().GetResult();

    /// <summary><see cref="LogoutAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryLogoutAsync(CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => LogoutAsync(cancellationToken));

    /// <inheritdoc cref="TryUpgradeGuestAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryUpgradeGuest(string newPassword, string? userName = null) =>
        Task.Run(() => TryUpgradeGuestAsync(newPassword, userName)).GetAwaiter().GetResult();

    /// <summary><see cref="UpgradeGuestAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryUpgradeGuestAsync(string newPassword, string? userName = null,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => UpgradeGuestAsync(newPassword, userName, cancellationToken));

    /// <inheritdoc cref="TryRequestDeletionAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult<AccountDeletionResult> TryRequestDeletion(string? currentPassword = null,
        string? provider = null, string? token = null, string? authorizationCode = null) =>
        Task.Run(() => TryRequestDeletionAsync(currentPassword, provider, token, authorizationCode)).GetAwaiter().GetResult();

    /// <summary><see cref="RequestDeletionAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult<AccountDeletionResult>> TryRequestDeletionAsync(string? currentPassword = null,
        string? provider = null, string? token = null, string? authorizationCode = null,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => RequestDeletionAsync(currentPassword, provider, token, authorizationCode, cancellationToken));

    #endregion
}
