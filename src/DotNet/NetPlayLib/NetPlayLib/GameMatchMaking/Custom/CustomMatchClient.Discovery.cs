using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Custom;

public sealed partial class CustomMatchClient
{
    #region Discovery

    /// <inheritdoc cref="ListModesAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public IReadOnlyList<MatchmakingMode> ListModes(string gameCode) =>
        Task.Run(() => ListModesAsync(gameCode)).GetAwaiter().GetResult();

    /// <summary>Lists the Custom Match modes that are enabled.</summary>
    public Task<IReadOnlyList<MatchmakingMode>> ListModesAsync(string gameCode,
        CancellationToken cancellationToken = default) =>
        connection.ListModesAsync(MatchmakingOpcode.ListCustomMatchModes, gameCode, cancellationToken);

    /// <inheritdoc cref="ListPublicRoomsAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public CustomRoomList ListPublicRooms(string gameCode, int? page = null, int? pageSize = null) =>
        Task.Run(() => ListPublicRoomsAsync(gameCode, page, pageSize)).GetAwaiter().GetResult();

    public async Task<CustomRoomList> ListPublicRoomsAsync(string gameCode, int? page = null, int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        var data = await connection.CommandAsync(MatchmakingOpcode.ListCustomMatches,
            new { gameCode, page, pageSize }, cancellationToken).ConfigureAwait(false);
        return MatchmakingFrameCodec.Read<CustomRoomList>(data);
    }

    #endregion
}
