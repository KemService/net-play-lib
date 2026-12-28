using System.Text.Json;

namespace NetPlayLib.GameMatchMaking.Protocol;

internal sealed record MatchmakingResponse(
    uint? RequestId, string? Action, bool Success, string? ErrorCode, string? ErrorMessage, JsonElement Data);
