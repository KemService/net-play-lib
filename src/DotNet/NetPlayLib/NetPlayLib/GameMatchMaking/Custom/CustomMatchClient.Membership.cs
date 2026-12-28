using System.Text.Json;
using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Custom;

public sealed partial class CustomMatchClient
{
    #region Membership

    /// <inheritdoc cref="CreateAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Create(string gameId, string mode, bool? isPublic = null, string? region = null, JsonElement? userData = null) =>
        Task.Run(() => CreateAsync(gameId, mode, isPublic, region, userData)).GetAwaiter().GetResult();

    public Task CreateAsync(string gameId, string mode, bool? isPublic = null, string? region = null, JsonElement? userData = null,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.CreateCustomMatch, new { gameId, mode, @public = isPublic, region, userData }, cancellationToken);

    /// <inheritdoc cref="JoinPublicRoomAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void JoinPublicRoom(string gameId, string customMatchId, JsonElement? userData = null) =>
        Task.Run(() => JoinPublicRoomAsync(gameId, customMatchId, userData)).GetAwaiter().GetResult();

    public Task JoinPublicRoomAsync(string gameId, string customMatchId, JsonElement? userData = null,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.JoinCustomMatch, new { gameId, customMatchId, userData }, cancellationToken);

    /// <inheritdoc cref="JoinByInviteAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void JoinByInvite(string gameId, string inviteCode, JsonElement? userData = null) =>
        Task.Run(() => JoinByInviteAsync(gameId, inviteCode, userData)).GetAwaiter().GetResult();

    public Task JoinByInviteAsync(string gameId, string inviteCode, JsonElement? userData = null,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.JoinCustomMatch, new { gameId, inviteCode, userData }, cancellationToken);

    /// <inheritdoc cref="LeaveAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Leave(string gameId, string customMatchId) =>
        Task.Run(() => LeaveAsync(gameId, customMatchId)).GetAwaiter().GetResult();

    public Task LeaveAsync(string gameId, string customMatchId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.LeaveCustomMatch, new { gameId, customMatchId }, cancellationToken);

    #endregion
}
