# Changelog

Versions: `1.0.0-beta`, then `1.0.1-beta`, `1.0.2-beta` and so on. The first stable version is `1.1.0`; there is no stable `1.0.x`. Git tags add a `v` in front.

During the beta, the public API may change in any version.

## 1.0.0-beta (2026-12-29)

First public version, released as source code only. There is no NuGet package. Not for production use.

### Features

- **Account:** username and password, social and guest sign-in; sessions with automatic token refresh; linked sign-in methods, password, email, profile, avatar and account deletion; games, bans and versioned game data.
- **Matchmaking:** solo queue, teams and custom rooms, with events for match results and room state.
- **Game Relay:** matchmade and Direct rooms over WebSocket, TCP or KCP; messaging, Master commands, room state and reconnect.
- **Three builds:** .NET 10, netstandard2.1 and a Unity package. Operations have `Async`, blocking and `Try...` forms.
- **ExampleChat:** a WPF sample that uses all three services.

Written for the client API of Account Service `1.0.0-beta`, and of Game Matchmaking Server and Game Relay Server as of the same date.

### Known limits

- The repository has no automated tests.
- WebGL is not supported in Unity.
- The Unity package was tested with Unity 6000.6 in Windows builds only, Mono and IL2CPP. Unity 2021.3 and mobile builds were not tested for this version.
- The .NET 10 and netstandard2.1 sources are separate copies. See [Building the package](docs/unity/building-package.md).
