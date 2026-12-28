using Newtonsoft.Json.Linq;
using NetPlayLib.GameRelay.Events;

namespace NetPlayLib.GameRelay.Room;

internal static class RoomStateReducer
{
    #region Reducing

    internal static RoomState Apply(RoomState state, RelayEvent message) =>
        message switch
        {
            PeerJoined joined => state with
            {
                Players = [.. state.Players.Where(player => player.PeerId != joined.PeerId),
                    new RoomPlayer(joined.PeerId, joined.PlayerId, joined.Team, true)]
            },
            PeerLeft { Reason: "disconnected" } left => state with
            {
                Players = [.. state.Players.Select(player =>
                    player.PeerId == left.PeerId ? player with { Connected = false } : player)]
            },
            PeerLeft left => state with
            {
                Players = [.. state.Players.Where(player => player.PeerId != left.PeerId)]
            },
            MasterAssigned assigned => state with { MasterPeerId = assigned.MasterPeerId },
            MasterChanged changed => state with { MasterPeerId = changed.MasterPeerId },
            RoomLockChanged lockChanged => state with { Locked = lockChanged.Locked },
            InviteCodeChanged invite => state with { InviteCode = invite.InviteCode },
            MatchStarted started => state with
            {
                Stage = RoomStage.InMatch, StartedAt = started.StartedAt, StartDeadlineAt = null, InviteCode = null
            },
            UserDataChanged { UserData: { } data } changed => state with
            {
                UserData = new Dictionary<string, JToken>(state.UserData) { [changed.PlayerId] = data.DeepClone() }
            },
            _ => state
        };

    #endregion
}
