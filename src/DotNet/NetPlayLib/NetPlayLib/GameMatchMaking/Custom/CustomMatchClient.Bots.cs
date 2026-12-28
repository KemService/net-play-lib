using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Custom;

public sealed partial class CustomMatchClient
{
    #region Bots

    /// <inheritdoc cref="AddBotAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void AddBot(string gameId, string customMatchId, int? team = null) =>
        Task.Run(() => AddBotAsync(gameId, customMatchId, team)).GetAwaiter().GetResult();

    public Task AddBotAsync(string gameId, string customMatchId, int? team = null,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.AddCustomMatchBot, new { gameId, customMatchId, team }, cancellationToken);

    /// <inheritdoc cref="RemoveBotAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void RemoveBot(string gameId, string customMatchId, string memberId) =>
        Task.Run(() => RemoveBotAsync(gameId, customMatchId, memberId)).GetAwaiter().GetResult();

    public Task RemoveBotAsync(string gameId, string customMatchId, string memberId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.RemoveCustomMatchBot, new { gameId, customMatchId, memberId }, cancellationToken);

    #endregion
}
