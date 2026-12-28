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

The libraries are released as source code; there is no NuGet package. You need the .NET 10 SDK or later. From your
project's folder, clone the version you want **next to** the project:

```powershell
git clone --branch v1.0.0-beta https://github.com/KemService/net-play-lib.git ../net-play-lib
```

Do not clone it inside the project's folder: the .NET SDK would compile the library's files into your project.

## .NET 10

From your project's folder, add references to the clone:

```powershell
dotnet add MyGame.csproj reference ../net-play-lib/src/DotNet/NetPlayLib/NetPlayLib/NetPlayLib.csproj ../net-play-lib/src/DotNet/NetPlayLib/GameRelayClient/GameRelayClient.csproj
```

## netstandard2.1

Reference `NetPlayLibStandard.csproj` and `GameRelayClientStandard.csproj` under `src/DotNet/NetPlayLibStandard`.

## Unity

See [Unity installation](../unity/installation.md).

Next: [quickstart](quickstart.md).
