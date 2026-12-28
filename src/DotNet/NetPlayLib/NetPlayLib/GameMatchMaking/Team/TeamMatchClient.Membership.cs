using System.Text.Json;
using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Team;

public sealed partial class TeamMatchClient
{
    #region Membership

    /// <inheritdoc cref="CreateAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Create(string gameId, string mode, string? region = null, JsonElement? userData = null) =>
        Task.Run(() => CreateAsync(gameId, mode, region, userData)).GetAwaiter().GetResult();

    public Task CreateAsync(string gameId, string mode, string? region = null, JsonElement? userData = null,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.CreateTeamMatch, new { gameId, mode, region, userData }, cancellationToken);

    /// <inheritdoc cref="JoinAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Join(string gameId, string inviteCode, JsonElement? userData = null) =>
        Task.Run(() => JoinAsync(gameId, inviteCode, userData)).GetAwaiter().GetResult();

    public Task JoinAsync(string gameId, string inviteCode, JsonElement? userData = null,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.JoinTeamMatch, new { gameId, inviteCode, userData }, cancellationToken);

    /// <inheritdoc cref="LeaveAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Leave(string gameId) =>
        Task.Run(() => LeaveAsync(gameId)).GetAwaiter().GetResult();

    public Task LeaveAsync(string gameId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.LeaveTeamMatch, new { gameId }, cancellationToken);

    #endregion
}
