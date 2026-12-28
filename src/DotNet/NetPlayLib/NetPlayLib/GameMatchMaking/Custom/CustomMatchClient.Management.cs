using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Custom;

public sealed partial class CustomMatchClient
{
    #region Management

    /// <inheritdoc cref="KickMemberAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void KickMember(string gameId, string customMatchId, string memberId) =>
        Task.Run(() => KickMemberAsync(gameId, customMatchId, memberId)).GetAwaiter().GetResult();

    public Task KickMemberAsync(string gameId, string customMatchId, string memberId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.KickCustomMatchMember, new { gameId, customMatchId, memberId }, cancellationToken);

    /// <inheritdoc cref="RotateInviteCodeAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void RotateInviteCode(string gameId, string customMatchId) =>
        Task.Run(() => RotateInviteCodeAsync(gameId, customMatchId)).GetAwaiter().GetResult();

    public Task RotateInviteCodeAsync(string gameId, string customMatchId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.RotateCustomMatchCode, new { gameId, customMatchId }, cancellationToken);

    /// <inheritdoc cref="ChangeTeamAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void ChangeTeam(string gameId, string customMatchId, int team) =>
        Task.Run(() => ChangeTeamAsync(gameId, customMatchId, team)).GetAwaiter().GetResult();

    public Task ChangeTeamAsync(string gameId, string customMatchId, int team,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.ChangeCustomMatchTeam, new { gameId, customMatchId, team }, cancellationToken);

    #endregion
}
