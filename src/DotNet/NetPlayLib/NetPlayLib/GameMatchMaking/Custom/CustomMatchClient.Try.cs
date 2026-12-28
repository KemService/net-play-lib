using System.Text.Json;
using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Custom;

public partial class CustomMatchClient
{
    #region Bots

    /// <inheritdoc cref="TryAddBotAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryAddBot(string gameCode, string customMatchId, int? team = null) =>
        Task.Run(() => TryAddBotAsync(gameCode, customMatchId, team)).GetAwaiter().GetResult();

    /// <summary><see cref="AddBotAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryAddBotAsync(string gameCode, string customMatchId, int? team = null,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => AddBotAsync(gameCode, customMatchId, team, cancellationToken));

    /// <inheritdoc cref="TryRemoveBotAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryRemoveBot(string gameCode, string customMatchId, string memberId) =>
        Task.Run(() => TryRemoveBotAsync(gameCode, customMatchId, memberId)).GetAwaiter().GetResult();

    /// <summary><see cref="RemoveBotAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryRemoveBotAsync(string gameCode, string customMatchId, string memberId,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => RemoveBotAsync(gameCode, customMatchId, memberId, cancellationToken));

    #endregion

    #region Discovery

    /// <inheritdoc cref="TryListModesAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult<IReadOnlyList<MatchmakingMode>> TryListModes(string gameCode) =>
        Task.Run(() => TryListModesAsync(gameCode)).GetAwaiter().GetResult();

    /// <summary><see cref="ListModesAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult<IReadOnlyList<MatchmakingMode>>> TryListModesAsync(string gameCode,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => ListModesAsync(gameCode, cancellationToken));

    /// <inheritdoc cref="TryListPublicRoomsAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult<CustomRoomList> TryListPublicRooms(string gameCode, int? page = null,
        int? pageSize = null) =>
        Task.Run(() => TryListPublicRoomsAsync(gameCode, page, pageSize)).GetAwaiter().GetResult();

    /// <summary><see cref="ListPublicRoomsAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult<CustomRoomList>> TryListPublicRoomsAsync(string gameCode, int? page = null,
        int? pageSize = null, CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => ListPublicRoomsAsync(gameCode, page, pageSize, cancellationToken));

    #endregion

    #region Management

    /// <inheritdoc cref="TryKickMemberAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryKickMember(string gameCode, string customMatchId, string memberId) =>
        Task.Run(() => TryKickMemberAsync(gameCode, customMatchId, memberId)).GetAwaiter().GetResult();

    /// <summary><see cref="KickMemberAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryKickMemberAsync(string gameCode, string customMatchId, string memberId,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => KickMemberAsync(gameCode, customMatchId, memberId, cancellationToken));

    /// <inheritdoc cref="TryRotateInviteCodeAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryRotateInviteCode(string gameCode, string customMatchId) =>
        Task.Run(() => TryRotateInviteCodeAsync(gameCode, customMatchId)).GetAwaiter().GetResult();

    /// <summary><see cref="RotateInviteCodeAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryRotateInviteCodeAsync(string gameCode, string customMatchId,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => RotateInviteCodeAsync(gameCode, customMatchId, cancellationToken));

    /// <inheritdoc cref="TryChangeTeamAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryChangeTeam(string gameCode, string customMatchId, int team) =>
        Task.Run(() => TryChangeTeamAsync(gameCode, customMatchId, team)).GetAwaiter().GetResult();

    /// <summary><see cref="ChangeTeamAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryChangeTeamAsync(string gameCode, string customMatchId, int team,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => ChangeTeamAsync(gameCode, customMatchId, team, cancellationToken));

    #endregion

    #region Matching

    /// <inheritdoc cref="TryStartAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryStart(string gameCode, string customMatchId) =>
        Task.Run(() => TryStartAsync(gameCode, customMatchId)).GetAwaiter().GetResult();

    /// <summary><see cref="StartAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryStartAsync(string gameCode, string customMatchId,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => StartAsync(gameCode, customMatchId, cancellationToken));

    /// <inheritdoc cref="TrySetReadyAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TrySetReady(string gameCode, string customMatchId, string readyId, bool ready) =>
        Task.Run(() => TrySetReadyAsync(gameCode, customMatchId, readyId, ready)).GetAwaiter().GetResult();

    /// <summary><see cref="SetReadyAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TrySetReadyAsync(string gameCode, string customMatchId, string readyId, bool ready,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => SetReadyAsync(gameCode, customMatchId, readyId, ready, cancellationToken));

    /// <inheritdoc cref="TryReturnAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryReturn(string gameCode, string customMatchId) =>
        Task.Run(() => TryReturnAsync(gameCode, customMatchId)).GetAwaiter().GetResult();

    /// <summary><see cref="ReturnAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryReturnAsync(string gameCode, string customMatchId,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => ReturnAsync(gameCode, customMatchId, cancellationToken));

    #endregion

    #region Membership

    /// <inheritdoc cref="TryCreateAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryCreate(string gameCode, string mode, bool? isPublic = null, string? region = null,
        JsonElement? userData = null) =>
        Task.Run(() => TryCreateAsync(gameCode, mode, isPublic, region, userData)).GetAwaiter().GetResult();

    /// <summary><see cref="CreateAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryCreateAsync(string gameCode, string mode, bool? isPublic = null,
        string? region = null, JsonElement? userData = null, CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => CreateAsync(gameCode, mode, isPublic, region, userData, cancellationToken));

    /// <inheritdoc cref="TryJoinPublicRoomAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryJoinPublicRoom(string gameCode, string customMatchId, JsonElement? userData = null) =>
        Task.Run(() => TryJoinPublicRoomAsync(gameCode, customMatchId, userData)).GetAwaiter().GetResult();

    /// <summary><see cref="JoinPublicRoomAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryJoinPublicRoomAsync(string gameCode, string customMatchId,
        JsonElement? userData = null, CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => JoinPublicRoomAsync(gameCode, customMatchId, userData, cancellationToken));

    /// <inheritdoc cref="TryJoinByInviteAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryJoinByInvite(string gameCode, string inviteCode, JsonElement? userData = null) =>
        Task.Run(() => TryJoinByInviteAsync(gameCode, inviteCode, userData)).GetAwaiter().GetResult();

    /// <summary><see cref="JoinByInviteAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryJoinByInviteAsync(string gameCode, string inviteCode,
        JsonElement? userData = null, CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => JoinByInviteAsync(gameCode, inviteCode, userData, cancellationToken));

    /// <inheritdoc cref="TryLeaveAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryLeave(string gameCode, string customMatchId) =>
        Task.Run(() => TryLeaveAsync(gameCode, customMatchId)).GetAwaiter().GetResult();

    /// <summary><see cref="LeaveAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryLeaveAsync(string gameCode, string customMatchId,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => LeaveAsync(gameCode, customMatchId, cancellationToken));

    #endregion
}
