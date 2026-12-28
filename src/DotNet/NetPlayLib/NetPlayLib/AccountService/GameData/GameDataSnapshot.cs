using System.Text.Json;

namespace NetPlayLib.AccountService.GameData;

public sealed record GameDataSnapshot(JsonElement UserData, long Version);

