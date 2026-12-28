using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Custom;

public sealed partial class CustomMatchClient
{
    #region Matching

    /// <inheritdoc cref="StartAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Start(string gameCode, string customMatchId) =>
        Task.Run(() => StartAsync(gameCode, customMatchId)).GetAwaiter().GetResult();

    public Task StartAsync(string gameCode, string customMatchId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.StartCustomMatch, new { gameCode, customMatchId }, cancellationToken);

    /// <inheritdoc cref="SetReadyAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void SetReady(string gameCode, string customMatchId, string readyId, bool ready) =>
        Task.Run(() => SetReadyAsync(gameCode, customMatchId, readyId, ready)).GetAwaiter().GetResult();

    public Task SetReadyAsync(string gameCode, string customMatchId, string readyId, bool ready,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.CustomMatchReady, new { gameCode, customMatchId, readyId, ready }, cancellationToken);

    /// <inheritdoc cref="ReturnAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Return(string gameCode, string customMatchId) =>
        Task.Run(() => ReturnAsync(gameCode, customMatchId)).GetAwaiter().GetResult();

    public Task ReturnAsync(string gameCode, string customMatchId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.CustomMatchReturn, new { gameCode, customMatchId }, cancellationToken);

    #endregion
}
