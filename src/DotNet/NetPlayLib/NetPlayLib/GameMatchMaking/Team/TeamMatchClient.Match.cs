using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Team;

public sealed partial class TeamMatchClient
{
    #region Matching

    /// <inheritdoc cref="FindAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Find(string gameId) =>
        Task.Run(() => FindAsync(gameId)).GetAwaiter().GetResult();

    public Task FindAsync(string gameId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.FindTeamMatch, new { gameId }, cancellationToken);

    /// <inheritdoc cref="CancelAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Cancel(string gameId) =>
        Task.Run(() => CancelAsync(gameId)).GetAwaiter().GetResult();

    public Task CancelAsync(string gameId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.CancelTeamMatch, new { gameId }, cancellationToken);

    /// <inheritdoc cref="SetReadyAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void SetReady(string gameId, string readyId, bool ready) =>
        Task.Run(() => SetReadyAsync(gameId, readyId, ready)).GetAwaiter().GetResult();

    public Task SetReadyAsync(string gameId, string readyId, bool ready,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.TeamMatchReady, new { gameId, readyId, ready }, cancellationToken);

    /// <inheritdoc cref="ReturnAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Return(string gameId) =>
        Task.Run(() => ReturnAsync(gameId)).GetAwaiter().GetResult();

    public Task ReturnAsync(string gameId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.TeamMatchReturn, new { gameId }, cancellationToken);

    #endregion
}
