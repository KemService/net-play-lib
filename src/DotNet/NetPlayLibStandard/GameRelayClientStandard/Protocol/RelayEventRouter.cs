using Newtonsoft.Json.Linq;
using NetPlayLib.GameRelay.Events;

namespace NetPlayLib.GameRelay.Protocol;

internal static class RelayEventRouter
{
    #region Routing

    internal static RelayEvent Read(RelayOpcode opcode, JToken data) =>
        opcode switch
        {
            RelayOpcode.PeerJoined => RelayJson.Read<PeerJoined>(data),
            RelayOpcode.PeerLeft => RelayJson.Read<PeerLeft>(data),
            RelayOpcode.MasterAssigned => RelayJson.Read<MasterAssigned>(data),
            RelayOpcode.MasterChanged => RelayJson.Read<MasterChanged>(data),
            RelayOpcode.RoomClosed => RelayJson.Read<RoomClosed>(data),
            RelayOpcode.Kicked => RelayJson.Read<Kicked>(data),
            RelayOpcode.RoomLockChanged => RelayJson.Read<RoomLockChanged>(data),
            RelayOpcode.InviteCodeChanged => RelayJson.Read<InviteCodeChanged>(data),
            RelayOpcode.MatchStarted => RelayJson.Read<MatchStarted>(data),
            RelayOpcode.ChatMessage => RelayJson.Read<ChatMessage>(data),
            RelayOpcode.UserData => RelayJson.Read<UserDataChanged>(data),
            _ => new UnknownRelayEvent((byte)opcode, data.DeepClone())
        };

    #endregion
}
