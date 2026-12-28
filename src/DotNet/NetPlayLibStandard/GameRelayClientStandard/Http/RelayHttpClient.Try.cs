using System.Net.Http.Headers;
using NetPlayLib.GameRelay.Protocol;
using NetPlayLib.Utils;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace NetPlayLib.GameRelay.Http;

public partial class RelayHttpClient
{
    #region Discovery

    /// <inheritdoc cref="TryIsHealthyAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public RelayResult<bool> TryIsHealthy() =>
        Task.Run(() => TryIsHealthyAsync()).GetAwaiter().GetResult();

    /// <summary><see cref="IsHealthyAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<RelayResult<bool>> TryIsHealthyAsync(CancellationToken cancellationToken = default) =>
        RelayResult.RunAsync(() => IsHealthyAsync(cancellationToken));

    /// <inheritdoc cref="TryGetProtocolsAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public RelayResult<RelayProtocols> TryGetProtocols() =>
        Task.Run(() => TryGetProtocolsAsync()).GetAwaiter().GetResult();

    /// <summary><see cref="GetProtocolsAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<RelayResult<RelayProtocols>> TryGetProtocolsAsync(CancellationToken cancellationToken = default) =>
        RelayResult.RunAsync(() => GetProtocolsAsync(cancellationToken));

    #endregion

    #region Rooms

    /// <inheritdoc cref="TryCreateDirectRoomAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public RelayResult<DirectRoom> TryCreateDirectRoom(int? maxPlayers = null) =>
        Task.Run(() => TryCreateDirectRoomAsync(maxPlayers)).GetAwaiter().GetResult();

    /// <summary><see cref="CreateDirectRoomAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<RelayResult<DirectRoom>> TryCreateDirectRoomAsync(int? maxPlayers = null,
        CancellationToken cancellationToken = default) =>
        RelayResult.RunAsync(() => CreateDirectRoomAsync(maxPlayers, cancellationToken));

    #endregion
}
