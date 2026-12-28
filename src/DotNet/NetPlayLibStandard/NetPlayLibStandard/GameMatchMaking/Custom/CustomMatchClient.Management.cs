using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Custom;

public sealed partial class CustomMatchClient
{
    #region Management

    /// <inheritdoc cref="KickMemberAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void KickMember(string gameCode, string customMatchId, string memberId) =>
        Task.Run(() => KickMemberAsync(gameCode, customMatchId, memberId)).GetAwaiter().GetResult();

    public Task KickMemberAsync(string gameCode, string customMatchId, string memberId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.KickCustomMatchMember, new { gameCode, customMatchId, memberId }, cancellationToken);

    /// <inheritdoc cref="RotateInviteCodeAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void RotateInviteCode(string gameCode, string customMatchId) =>
        Task.Run(() => RotateInviteCodeAsync(gameCode, customMatchId)).GetAwaiter().GetResult();

    public Task RotateInviteCodeAsync(string gameCode, string customMatchId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.RotateCustomMatchCode, new { gameCode, customMatchId }, cancellationToken);

    /// <inheritdoc cref="ChangeTeamAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void ChangeTeam(string gameCode, string customMatchId, int team) =>
        Task.Run(() => ChangeTeamAsync(gameCode, customMatchId, team)).GetAwaiter().GetResult();

    public Task ChangeTeamAsync(string gameCode, string customMatchId, int team,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.ChangeCustomMatchTeam, new { gameCode, customMatchId, team }, cancellationToken);

    #endregion
}
