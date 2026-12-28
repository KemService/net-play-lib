using System.Text.Json;
using System.Text.Json.Serialization;

namespace NetPlayLib.GameMatchMaking.Protocol;

internal static class MatchmakingFrameCodec
{
    internal const int HeaderSize = 3;

    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    internal static byte[] Command(MatchmakingOpcode opcode, uint requestId, object data) =>
        Frame(opcode, JsonSerializer.SerializeToUtf8Bytes(new { requestId, data }, Json));

    internal static byte[] Frame(MatchmakingOpcode opcode, ReadOnlySpan<byte> payload)
    {
        var frame = new byte[HeaderSize + payload.Length];
        frame[0] = (byte)opcode;
        payload.CopyTo(frame.AsSpan(HeaderSize));
        return frame;
    }

    internal static T Read<T>(JsonElement data) =>
        data.Deserialize<T>(Json) ?? throw new InvalidDataException("Missing matchmaking payload.");
}
