using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Team;

public sealed partial class TeamMatchClient
{
    #region Management

    /// <inheritdoc cref="RotateInviteCodeAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void RotateInviteCode(string gameId) =>
        Task.Run(() => RotateInviteCodeAsync(gameId)).GetAwaiter().GetResult();

    public Task RotateInviteCodeAsync(string gameId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.RotateTeamMatchCode, new { gameId }, cancellationToken);

    /// <inheritdoc cref="KickMemberAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void KickMember(string gameId, string memberId) =>
        Task.Run(() => KickMemberAsync(gameId, memberId)).GetAwaiter().GetResult();

    public Task KickMemberAsync(string gameId, string memberId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.KickTeamMatchMember, new { gameId, memberId }, cancellationToken);

    #endregion
}
