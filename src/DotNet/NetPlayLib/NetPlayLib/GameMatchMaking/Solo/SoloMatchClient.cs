using System.Text.Json;
using NetPlayLib.GameMatchMaking.Connection;
using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Solo;

public sealed class SoloMatchClient
{
    #region Fields

    private readonly MatchmakingConnection connection;

    #endregion

    #region Constructors

    internal SoloMatchClient(MatchmakingConnection connection) => this.connection = connection;

    #endregion

    #region Matching

    /// <inheritdoc cref="FindAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Find(string gameId, string mode, string? region = null, JsonElement? userData = null) =>
        Task.Run(() => FindAsync(gameId, mode, region, userData)).GetAwaiter().GetResult();

    public Task FindAsync(string gameId, string mode, string? region = null, JsonElement? userData = null,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.FindSoloMatch, new { gameId, mode, region, userData }, cancellationToken);

    /// <inheritdoc cref="CancelAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Cancel(string? ticketId = null) =>
        Task.Run(() => CancelAsync(ticketId)).GetAwaiter().GetResult();

    public Task CancelAsync(string? ticketId = null,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.CancelSoloMatch, new { ticketId }, cancellationToken);

    #endregion
}
