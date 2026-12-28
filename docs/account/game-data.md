# Game data

`user.GameData` (`GameDataClient`) stores one JSON object per player and game.

| Method | Returns |
| --- | --- |
| `GetAsync(gameCode)` | `GameDataSnapshot(UserData, Version)` |
| `SaveAsync(gameCode, userData, expectedVersion)` | The saved snapshot with its new version |

`UserData` is a `JsonElement` in the .NET 10 build and a `JToken` in the netstandard2.1 build. `userData` must be a
JSON object and replaces the whole previous object. The size limit is set per game (512 KB by default, at most 1 MB).

```csharp
// .NET 10 build
var current = await user.GameData.GetAsync(gameCode);
using var document = JsonDocument.Parse("""{ "coins": 10 }""");

try
{
    await user.GameData.SaveAsync(gameCode, document.RootElement, current.Version);
}
catch (GameDataConflictException conflict)
{
    // Someone else saved. Merge into conflict.Current.UserData and save with conflict.Current.Version.
}
```

```csharp
// netstandard2.1 / Unity build
var current = await user.GameData.GetAsync(gameCode);
var data = (JObject)current.UserData.DeepClone();
data["coins"] = 10;
await user.GameData.SaveAsync(gameCode, data, current.Version);
```

On `DATA_CONFLICT` do not resend your old copy. Read again after a match, because game services can change the data.
