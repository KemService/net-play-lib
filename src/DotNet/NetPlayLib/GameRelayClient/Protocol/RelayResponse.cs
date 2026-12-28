using System.Text.Json;

namespace NetPlayLib.GameRelay.Protocol;

internal sealed record RelayResponse(
    uint? RequestId, string? Action, bool Success, string? ErrorCode, string? ErrorMessage, JsonElement? Data);

internal sealed record InviteCodeResult(string InviteCode);
