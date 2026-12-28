using System.Text.Json;
using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Team;

public partial class TeamMatchClient
{
    #region Discovery

    /// <inheritdoc cref="TryListModesAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult<IReadOnlyList<MatchmakingMode>> TryListModes(string gameCode) =>
        Task.Run(() => TryListModesAsync(gameCode)).GetAwaiter().GetResult();

    /// <summary><see cref="ListModesAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult<IReadOnlyList<MatchmakingMode>>> TryListModesAsync(string gameCode,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => ListModesAsync(gameCode, cancellationToken));

    #endregion

    #region Management

    /// <inheritdoc cref="TryRotateInviteCodeAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryRotateInviteCode(string gameCode) =>
        Task.Run(() => TryRotateInviteCodeAsync(gameCode)).GetAwaiter().GetResult();

    /// <summary><see cref="RotateInviteCodeAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryRotateInviteCodeAsync(string gameCode,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => RotateInviteCodeAsync(gameCode, cancellationToken));

    /// <inheritdoc cref="TryKickMemberAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryKickMember(string gameCode, string memberId) =>
        Task.Run(() => TryKickMemberAsync(gameCode, memberId)).GetAwaiter().GetResult();

    /// <summary><see cref="KickMemberAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryKickMemberAsync(string gameCode, string memberId,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => KickMemberAsync(gameCode, memberId, cancellationToken));

    #endregion

    #region Matching

    /// <inheritdoc cref="TryFindAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryFind(string gameCode) =>
        Task.Run(() => TryFindAsync(gameCode)).GetAwaiter().GetResult();

    /// <summary><see cref="FindAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryFindAsync(string gameCode, CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => FindAsync(gameCode, cancellationToken));

    /// <inheritdoc cref="TryCancelAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryCancel(string gameCode) =>
        Task.Run(() => TryCancelAsync(gameCode)).GetAwaiter().GetResult();

    /// <summary><see cref="CancelAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryCancelAsync(string gameCode, CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => CancelAsync(gameCode, cancellationToken));

    /// <inheritdoc cref="TrySetReadyAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TrySetReady(string gameCode, string readyId, bool ready) =>
        Task.Run(() => TrySetReadyAsync(gameCode, readyId, ready)).GetAwaiter().GetResult();

    /// <summary><see cref="SetReadyAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TrySetReadyAsync(string gameCode, string readyId, bool ready,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => SetReadyAsync(gameCode, readyId, ready, cancellationToken));

    /// <inheritdoc cref="TryReturnAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryReturn(string gameCode) =>
        Task.Run(() => TryReturnAsync(gameCode)).GetAwaiter().GetResult();

    /// <summary><see cref="ReturnAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryReturnAsync(string gameCode, CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => ReturnAsync(gameCode, cancellationToken));

    #endregion

    #region Membership

    /// <inheritdoc cref="TryCreateAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryCreate(string gameCode, string mode, string? region = null,
        JsonElement? userData = null) =>
        Task.Run(() => TryCreateAsync(gameCode, mode, region, userData)).GetAwaiter().GetResult();

    /// <summary><see cref="CreateAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryCreateAsync(string gameCode, string mode, string? region = null,
        JsonElement? userData = null, CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => CreateAsync(gameCode, mode, region, userData, cancellationToken));

    /// <inheritdoc cref="TryJoinAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryJoin(string gameCode, string inviteCode, JsonElement? userData = null) =>
        Task.Run(() => TryJoinAsync(gameCode, inviteCode, userData)).GetAwaiter().GetResult();

    /// <summary><see cref="JoinAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryJoinAsync(string gameCode, string inviteCode, JsonElement? userData = null,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => JoinAsync(gameCode, inviteCode, userData, cancellationToken));

    /// <inheritdoc cref="TryLeaveAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryLeave(string gameCode) =>
        Task.Run(() => TryLeaveAsync(gameCode)).GetAwaiter().GetResult();

    /// <summary><see cref="LeaveAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryLeaveAsync(string gameCode, CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => LeaveAsync(gameCode, cancellationToken));

    #endregion
}
