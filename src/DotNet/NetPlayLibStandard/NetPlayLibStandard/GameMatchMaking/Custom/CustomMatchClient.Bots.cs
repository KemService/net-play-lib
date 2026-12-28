using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Custom;

public sealed partial class CustomMatchClient
{
    #region Bots

    /// <inheritdoc cref="AddBotAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void AddBot(string gameCode, string customMatchId, int? team = null) =>
        Task.Run(() => AddBotAsync(gameCode, customMatchId, team)).GetAwaiter().GetResult();

    public Task AddBotAsync(string gameCode, string customMatchId, int? team = null,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.AddCustomMatchBot, new { gameCode, customMatchId, team }, cancellationToken);

    /// <inheritdoc cref="RemoveBotAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void RemoveBot(string gameCode, string customMatchId, string memberId) =>
        Task.Run(() => RemoveBotAsync(gameCode, customMatchId, memberId)).GetAwaiter().GetResult();

    public Task RemoveBotAsync(string gameCode, string customMatchId, string memberId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.RemoveCustomMatchBot, new { gameCode, customMatchId, memberId }, cancellationToken);

    #endregion
}
