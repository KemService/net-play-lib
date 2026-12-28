using System.Net;
using System.Text.Json;
using NetPlayLib.AccountService.Session;

namespace NetPlayLib.AccountService.GameData;

public partial class GameDataClient
{
    #region Game data

    /// <inheritdoc cref="TryGetAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult<GameDataSnapshot> TryGet(string gameCode) =>
        Task.Run(() => TryGetAsync(gameCode)).GetAwaiter().GetResult();

    /// <summary><see cref="GetAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult<GameDataSnapshot>> TryGetAsync(string gameCode,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => GetAsync(gameCode, cancellationToken));

    /// <inheritdoc cref="TrySaveAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public NetPlayResult<GameDataSnapshot> TrySave(string gameCode, JsonElement userData, long expectedVersion) =>
        Task.Run(() => TrySaveAsync(gameCode, userData, expectedVersion)).GetAwaiter().GetResult();

    /// <summary><see cref="SaveAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<NetPlayResult<GameDataSnapshot>> TrySaveAsync(string gameCode, JsonElement userData,
        long expectedVersion, CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => SaveAsync(gameCode, userData, expectedVersion, cancellationToken));

    #endregion
}
