using Newtonsoft.Json.Linq;

namespace NetPlayLib.GameRelay.Protocol;

internal sealed record RelayResponse(
    uint? RequestId, string? Action, bool Success, string? ErrorCode, string? ErrorMessage, JToken? Data);

internal sealed record InviteCodeResult(string InviteCode);
