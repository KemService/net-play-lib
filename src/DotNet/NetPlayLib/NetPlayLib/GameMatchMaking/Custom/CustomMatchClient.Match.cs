using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Custom;

public sealed partial class CustomMatchClient
{
    #region Matching

    /// <inheritdoc cref="StartAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Start(string gameId, string customMatchId) =>
        Task.Run(() => StartAsync(gameId, customMatchId)).GetAwaiter().GetResult();

    public Task StartAsync(string gameId, string customMatchId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.StartCustomMatch, new { gameId, customMatchId }, cancellationToken);

    /// <inheritdoc cref="SetReadyAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void SetReady(string gameId, string customMatchId, string readyId, bool ready) =>
        Task.Run(() => SetReadyAsync(gameId, customMatchId, readyId, ready)).GetAwaiter().GetResult();

    public Task SetReadyAsync(string gameId, string customMatchId, string readyId, bool ready,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.CustomMatchReady, new { gameId, customMatchId, readyId, ready }, cancellationToken);

    /// <inheritdoc cref="ReturnAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Return(string gameId, string customMatchId) =>
        Task.Run(() => ReturnAsync(gameId, customMatchId)).GetAwaiter().GetResult();

    public Task ReturnAsync(string gameId, string customMatchId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.CustomMatchReturn, new { gameId, customMatchId }, cancellationToken);

    #endregion
}
