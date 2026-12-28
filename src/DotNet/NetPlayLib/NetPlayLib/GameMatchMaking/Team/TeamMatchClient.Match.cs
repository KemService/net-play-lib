using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Team;

public sealed partial class TeamMatchClient
{
    #region Matching

    /// <inheritdoc cref="FindAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Find(string gameCode) =>
        Task.Run(() => FindAsync(gameCode)).GetAwaiter().GetResult();

    public Task FindAsync(string gameCode,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.FindTeamMatch, new { gameCode }, cancellationToken);

    /// <inheritdoc cref="CancelAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Cancel(string gameCode) =>
        Task.Run(() => CancelAsync(gameCode)).GetAwaiter().GetResult();

    public Task CancelAsync(string gameCode,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.CancelTeamMatch, new { gameCode }, cancellationToken);

    /// <inheritdoc cref="SetReadyAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void SetReady(string gameCode, string readyId, bool ready) =>
        Task.Run(() => SetReadyAsync(gameCode, readyId, ready)).GetAwaiter().GetResult();

    public Task SetReadyAsync(string gameCode, string readyId, bool ready,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.TeamMatchReady, new { gameCode, readyId, ready }, cancellationToken);

    /// <inheritdoc cref="ReturnAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Return(string gameCode) =>
        Task.Run(() => ReturnAsync(gameCode)).GetAwaiter().GetResult();

    public Task ReturnAsync(string gameCode,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.TeamMatchReturn, new { gameCode }, cancellationToken);

    #endregion
}
