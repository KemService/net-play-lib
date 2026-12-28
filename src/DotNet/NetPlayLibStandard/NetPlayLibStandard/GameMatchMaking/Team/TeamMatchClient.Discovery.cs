using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Team;

public sealed partial class TeamMatchClient
{
    #region Discovery

    /// <inheritdoc cref="ListModesAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public IReadOnlyList<MatchmakingMode> ListModes(string gameCode) =>
        Task.Run(() => ListModesAsync(gameCode)).GetAwaiter().GetResult();

    /// <summary>Lists the Team Match modes that can be used.</summary>
    public Task<IReadOnlyList<MatchmakingMode>> ListModesAsync(string gameCode,
        CancellationToken cancellationToken = default) =>
        connection.ListModesAsync(MatchmakingOpcode.ListTeamMatchModes, gameCode, cancellationToken);

    #endregion
}
