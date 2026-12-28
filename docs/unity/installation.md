# Installation

## Add the package

**Package Manager → + → Add package from git URL**:

```
https://github.com/KemService/net-play-lib.git?path=src/Unity/com.kemservice.netplaylib#v1.0.0-beta
```

`#v1.0.0-beta` pins the version. Without it Unity installs the latest commit of `main`.

Or **Add package from disk** and pick `src/Unity/com.kemservice.netplaylib/package.json` from a clone.

Unity installs `com.unity.nuget.newtonsoft-json` with it.

## Project settings

| Setting | Value |
| --- | --- |
| Player → Api Compatibility Level | **.NET Standard 2.1** |
| Player → Internet Access (Android) | **Require** |

## What is in the package

| Path | Content |
| --- | --- |
| `Runtime/Plugins/NetPlayLibStandard.dll` | Account and matchmaking |
| `Runtime/Plugins/GameRelayClientStandard.dll` | Relay |
| `Runtime/Plugins/System.Threading.Channels.dll` | Dependency |
| `Runtime/UnitySessionStore.cs` | [Session storage](session-storage.md) |
| `LICENSE.md`, `Third Party Notices.md` | Licenses |
| `Editor/LinkXmlProcessor.cs`, `link.xml` | [Stripping rules](il2cpp.md) |

## Assembly definitions

Scripts without an `.asmdef` see the package automatically. In your own assembly definition, add a reference to
`KemService.NetPlayLib`.

## Namespaces

```csharp
using NetPlayLib;                        // User
using NetPlayLib.AccountService;         // AccountClient
using NetPlayLib.AccountService.Session; // SavedSession, ISessionStore
using NetPlayLib.GameMatchMaking;        // MatchmakingClient, MatchFound
using NetPlayLib.GameMatchMaking.Solo;   // MatchQueued, MatchFailed
using NetPlayLib.GameMatchMaking.Team;   // TeamSnapshot
using NetPlayLib.GameMatchMaking.Custom; // CustomRoomSnapshot
using NetPlayLib.GameRelay;              // RelayClient
using NetPlayLib.GameRelay.Events;       // RelayEvent types
using NetPlayLib.GameRelay.Http;         // RelayHttpClient
using NetPlayLib.UnitySupport;           // UnitySessionStore
```

Next: [quickstart](quickstart.md).
