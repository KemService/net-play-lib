using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Team;

public sealed partial class TeamMatchClient
{
    #region Management

    /// <inheritdoc cref="RotateInviteCodeAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void RotateInviteCode(string gameCode) =>
        Task.Run(() => RotateInviteCodeAsync(gameCode)).GetAwaiter().GetResult();

    public Task RotateInviteCodeAsync(string gameCode,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.RotateTeamMatchCode, new { gameCode }, cancellationToken);

    /// <inheritdoc cref="KickMemberAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void KickMember(string gameCode, string memberId) =>
        Task.Run(() => KickMemberAsync(gameCode, memberId)).GetAwaiter().GetResult();

    public Task KickMemberAsync(string gameCode, string memberId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.KickTeamMatchMember, new { gameCode, memberId }, cancellationToken);

    #endregion
}
