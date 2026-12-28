using System.Text.Json;
using NetPlayLib.GameMatchMaking.Connection;
using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Solo;

public sealed partial class SoloMatchClient
{
    #region Fields

    private readonly MatchmakingConnection connection;

    #endregion

    #region Constructors

    internal SoloMatchClient(MatchmakingConnection connection) => this.connection = connection;

    #endregion

    #region Discovery

    /// <inheritdoc cref="ListModesAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public IReadOnlyList<MatchmakingMode> ListModes(string gameCode) =>
        Task.Run(() => ListModesAsync(gameCode)).GetAwaiter().GetResult();

    /// <summary>Lists the Solo Match modes that are enabled.</summary>
    public Task<IReadOnlyList<MatchmakingMode>> ListModesAsync(string gameCode,
        CancellationToken cancellationToken = default) =>
        connection.ListModesAsync(MatchmakingOpcode.ListSoloMatchModes, gameCode, cancellationToken);

    #endregion

    #region Matching

    /// <inheritdoc cref="FindAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Find(string gameCode, string mode, string? region = null, JsonElement? userData = null) =>
        Task.Run(() => FindAsync(gameCode, mode, region, userData)).GetAwaiter().GetResult();

    public Task FindAsync(string gameCode, string mode, string? region = null, JsonElement? userData = null,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.FindSoloMatch, new { gameCode, mode, region, userData }, cancellationToken);

    /// <inheritdoc cref="CancelAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Cancel(string? ticketId = null) =>
        Task.Run(() => CancelAsync(ticketId)).GetAwaiter().GetResult();

    public Task CancelAsync(string? ticketId = null,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.CancelSoloMatch, new { ticketId }, cancellationToken);

    #endregion
}
