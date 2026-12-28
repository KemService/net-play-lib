using System.Text.Json;
using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Team;

public sealed partial class TeamMatchClient
{
    #region Membership

    /// <inheritdoc cref="CreateAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Create(string gameCode, string mode, string? region = null, JsonElement? userData = null) =>
        Task.Run(() => CreateAsync(gameCode, mode, region, userData)).GetAwaiter().GetResult();

    public Task CreateAsync(string gameCode, string mode, string? region = null, JsonElement? userData = null,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.CreateTeamMatch, new { gameCode, mode, region, userData }, cancellationToken);

    /// <inheritdoc cref="JoinAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Join(string gameCode, string inviteCode, JsonElement? userData = null) =>
        Task.Run(() => JoinAsync(gameCode, inviteCode, userData)).GetAwaiter().GetResult();

    public Task JoinAsync(string gameCode, string inviteCode, JsonElement? userData = null,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.JoinTeamMatch, new { gameCode, inviteCode, userData }, cancellationToken);

    /// <inheritdoc cref="LeaveAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Leave(string gameCode) =>
        Task.Run(() => LeaveAsync(gameCode)).GetAwaiter().GetResult();

    public Task LeaveAsync(string gameCode,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.LeaveTeamMatch, new { gameCode }, cancellationToken);

    #endregion
}
