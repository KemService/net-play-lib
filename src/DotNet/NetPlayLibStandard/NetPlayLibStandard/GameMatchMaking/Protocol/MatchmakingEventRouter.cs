using Newtonsoft.Json.Linq;
using NetPlayLib.GameMatchMaking.Custom;
using NetPlayLib.GameMatchMaking.Solo;
using NetPlayLib.GameMatchMaking.Team;

namespace NetPlayLib.GameMatchMaking.Protocol;

internal static class MatchmakingEventRouter
{
    #region Routing

    internal static MatchmakingEvent Read(MatchmakingOpcode opcode, JToken data) =>
        opcode switch
        {
            MatchmakingOpcode.Queued => MatchmakingFrameCodec.Read<MatchQueued>(data),
            MatchmakingOpcode.Canceled => MatchmakingFrameCodec.Read<MatchCanceled>(data),
            MatchmakingOpcode.MatchFound => MatchmakingFrameCodec.Read<MatchFound>(data),
            MatchmakingOpcode.MatchFailed => MatchmakingFrameCodec.Read<MatchFailed>(data),
            MatchmakingOpcode.TeamMatchUpdated => MatchmakingFrameCodec.Read<TeamSnapshot>(data),
            MatchmakingOpcode.TeamMatchInvite => MatchmakingFrameCodec.Read<TeamInvite>(data),
            MatchmakingOpcode.TeamMatchLeft => MatchmakingFrameCodec.Read<TeamLeft>(data),
            MatchmakingOpcode.CustomMatchUpdated => MatchmakingFrameCodec.Read<CustomRoomSnapshot>(data),
            MatchmakingOpcode.CustomMatchInvite => MatchmakingFrameCodec.Read<CustomRoomInvite>(data),
            MatchmakingOpcode.CustomMatchLeft => MatchmakingFrameCodec.Read<CustomRoomLeft>(data),
            MatchmakingOpcode.CustomMatchStartFailed => MatchmakingFrameCodec.Read<CustomMatchStartFailed>(data),
            _ => new UnknownMatchmakingEvent((byte)opcode, data.DeepClone())
        };

    #endregion
}
