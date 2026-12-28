# Installation

Net Play Lib is two independent libraries. Reference what you need.

| Library | Content |
| --- | --- |
| `NetPlayLib` | [Account](../account/README.md) and [matchmaking](../matchmaking/README.md) |
| `GameRelayClient` | [Game Relay](../relay/README.md) |

There are two builds of each.

| Build | Sources | Dependencies | JSON type in the API |
| --- | --- | --- | --- |
| .NET 10 | `src/DotNet/NetPlayLib` | none | `System.Text.Json.JsonElement` |
| netstandard2.1 | `src/DotNet/NetPlayLibStandard` | `Newtonsoft.Json`, `System.Threading.Channels` | `Newtonsoft.Json.Linq.JToken` |

The class and method names are the same. Only the JSON values differ: `userData`, `GameDataSnapshot.UserData`,
`UserDataChanged.UserData`, `AccountException.ErrorData` and the `Data` of unknown events.

## .NET 10

From a clone of the repository, add project references:

```powershell
dotnet add MyGame.csproj reference net-play-lib/src/DotNet/NetPlayLib/NetPlayLib/NetPlayLib.csproj net-play-lib/src/DotNet/NetPlayLib/GameRelayClient/GameRelayClient.csproj
```

## netstandard2.1

Reference `NetPlayLibStandard.csproj` and `GameRelayClientStandard.csproj` under `src/DotNet/NetPlayLibStandard`.

## Unity

See [Unity installation](../unity/installation.md).

Next: [quickstart](quickstart.md).
