using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Custom;

public sealed partial class CustomMatchClient
{
    #region Discovery

    /// <inheritdoc cref="ListPublicRoomsAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public CustomRoomList ListPublicRooms(string gameId, int? page = null, int? pageSize = null) =>
        Task.Run(() => ListPublicRoomsAsync(gameId, page, pageSize)).GetAwaiter().GetResult();

    public async Task<CustomRoomList> ListPublicRoomsAsync(string gameId, int? page = null, int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        var data = await connection.CommandAsync(MatchmakingOpcode.ListCustomMatches,
            new { gameId, page, pageSize }, cancellationToken).ConfigureAwait(false);
        return MatchmakingFrameCodec.Read<CustomRoomList>(data);
    }

    #endregion
}
