using Newtonsoft.Json.Linq;

namespace NetPlayLib.GameMatchMaking.Protocol;

internal sealed record MatchmakingResponse(
    uint? RequestId, string? Action, bool Success, string? ErrorCode, string? ErrorMessage, JToken Data);
