using System.Text.Json;
using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Custom;

public sealed partial class CustomMatchClient
{
    #region Membership

    /// <inheritdoc cref="CreateAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Create(string gameCode, string mode, bool? isPublic = null, string? region = null, JsonElement? userData = null) =>
        Task.Run(() => CreateAsync(gameCode, mode, isPublic, region, userData)).GetAwaiter().GetResult();

    public Task CreateAsync(string gameCode, string mode, bool? isPublic = null, string? region = null, JsonElement? userData = null,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.CreateCustomMatch, new { gameCode, mode, @public = isPublic, region, userData }, cancellationToken);

    /// <inheritdoc cref="JoinPublicRoomAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void JoinPublicRoom(string gameCode, string customMatchId, JsonElement? userData = null) =>
        Task.Run(() => JoinPublicRoomAsync(gameCode, customMatchId, userData)).GetAwaiter().GetResult();

    public Task JoinPublicRoomAsync(string gameCode, string customMatchId, JsonElement? userData = null,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.JoinCustomMatch, new { gameCode, customMatchId, userData }, cancellationToken);

    /// <inheritdoc cref="JoinByInviteAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void JoinByInvite(string gameCode, string inviteCode, JsonElement? userData = null) =>
        Task.Run(() => JoinByInviteAsync(gameCode, inviteCode, userData)).GetAwaiter().GetResult();

    public Task JoinByInviteAsync(string gameCode, string inviteCode, JsonElement? userData = null,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.JoinCustomMatch, new { gameCode, inviteCode, userData }, cancellationToken);

    /// <inheritdoc cref="LeaveAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Leave(string gameCode, string customMatchId) =>
        Task.Run(() => LeaveAsync(gameCode, customMatchId)).GetAwaiter().GetResult();

    public Task LeaveAsync(string gameCode, string customMatchId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.LeaveCustomMatch, new { gameCode, customMatchId }, cancellationToken);

    #endregion
}
