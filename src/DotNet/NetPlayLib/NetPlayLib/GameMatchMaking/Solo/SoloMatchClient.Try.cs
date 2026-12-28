using System.Text.Json;
using NetPlayLib.GameMatchMaking.Connection;
using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Solo;

public partial class SoloMatchClient
{
    #region Discovery

    /// <inheritdoc cref="TryListModesAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult<IReadOnlyList<MatchmakingMode>> TryListModes(string gameCode) =>
        Task.Run(() => TryListModesAsync(gameCode)).GetAwaiter().GetResult();

    /// <summary><see cref="ListModesAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult<IReadOnlyList<MatchmakingMode>>> TryListModesAsync(string gameCode,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => ListModesAsync(gameCode, cancellationToken));

    #endregion

    #region Matching

    /// <inheritdoc cref="TryFindAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryFind(string gameCode, string mode, string? region = null,
        JsonElement? userData = null) =>
        Task.Run(() => TryFindAsync(gameCode, mode, region, userData)).GetAwaiter().GetResult();

    /// <summary><see cref="FindAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryFindAsync(string gameCode, string mode, string? region = null,
        JsonElement? userData = null, CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => FindAsync(gameCode, mode, region, userData, cancellationToken));

    /// <inheritdoc cref="TryCancelAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult TryCancel(string? ticketId = null) =>
        Task.Run(() => TryCancelAsync(ticketId)).GetAwaiter().GetResult();

    /// <summary><see cref="CancelAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult> TryCancelAsync(string? ticketId = null,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => CancelAsync(ticketId, cancellationToken));

    #endregion
}
