using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NetPlayLib.GameMatchMaking.Custom;
using NetPlayLib.GameMatchMaking.Team;
using NetPlayLib.Utils;

namespace NetPlayLib.GameMatchMaking.Protocol;

internal static class MatchmakingFrameCodec
{
    #region Fields

    internal const int HeaderSize = 3;

    #endregion

    #region Encoding

    internal static byte[] Command(MatchmakingOpcode opcode, uint requestId, object data) =>
        Frame(opcode, StrictJson.Serialize(new { requestId, data }));

    internal static byte[] Frame(MatchmakingOpcode opcode, ReadOnlySpan<byte> payload)
    {
        var frame = new byte[HeaderSize + payload.Length];
        frame[0] = (byte)opcode;
        payload.CopyTo(frame.AsSpan(HeaderSize));
        return frame;
    }

    #endregion

    #region Decoding

    internal static T Read<T>(JToken data) where T : class
    {
        T? value;
        try
        {
            value = StrictJson.Deserialize<T>(data);
        }
        catch (JsonException)
        {
            // The original message can quote payload content.
            throw new InvalidDataException($"Invalid matchmaking payload for {typeof(T).Name}.");
        }

        if (value is null || !IsValid(value))
            throw new InvalidDataException($"Invalid matchmaking payload for {typeof(T).Name}.");
        return value;
    }

    // Nullability annotations do not cover list elements or value ranges.
    private static bool IsValid(object value) =>
        value switch
        {
            MatchFound match => !string.IsNullOrWhiteSpace(match.ServerHost) && !string.IsNullOrWhiteSpace(match.JoinToken)
                && match.ServerPort is >= 1 and <= 65535 && HasNoNull(match.Players),
            TeamSnapshot team => HasNoNull(team.Members),
            CustomRoomSnapshot room => HasNoNull(room.Members),
            CustomRoomList list => HasNoNull(list.Items),
            MatchmakingGameList games => HasNoNull(games.Items),
            MatchmakingModeList modes => HasNoNull(modes.Items),
            _ => true
        };

    private static bool HasNoNull<T>(IReadOnlyList<T> items) => items.All(item => item is not null);

    #endregion
}
