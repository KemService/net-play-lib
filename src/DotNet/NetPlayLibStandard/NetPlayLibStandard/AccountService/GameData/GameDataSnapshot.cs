using Newtonsoft.Json.Linq;

namespace NetPlayLib.AccountService.GameData;

public sealed record GameDataSnapshot(JToken UserData, long Version);

