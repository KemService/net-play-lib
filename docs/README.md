# Net Play Lib documentation

Client libraries for KemService **Account Service**, **Game Matchmaking Server** and **Game Relay Server**.

## Start here

1. [Installation](getting-started/installation.md)
2. [Quickstart](getting-started/quickstart.md)
3. [Concepts](getting-started/concepts.md)

Also: [error handling](getting-started/error-handling.md), [security](getting-started/security.md).

## Modules

| Module | Pages |
| --- | --- |
| [Account](account/README.md) | [Signing in](account/sign-in.md), [sessions](account/sessions.md), [profile](account/profile.md), [identities and password](account/identities-password.md), [game data](account/game-data.md), [games and bans](account/games-bans.md), [errors](account/errors.md) |
| [Matchmaking](matchmaking/README.md) | [Solo](matchmaking/solo.md), [team](matchmaking/team.md), [custom rooms](matchmaking/custom-rooms.md), [custom start](matchmaking/custom-match-start.md), [events](matchmaking/events.md), [errors](matchmaking/errors.md) |
| [Game Relay](relay/README.md) | [Quickstart](relay/quickstart.md), [options and transports](relay/options-transports.md), [joining](relay/joining.md), [Direct rooms](relay/direct-rooms.md), [reconnect](relay/reconnect.md), [messaging](relay/messaging.md), [Master](relay/master.md), [events](relay/events.md), [room state](relay/room-state.md), [HTTP](relay/http.md), [errors](relay/errors.md) |
| [Unity](unity/README.md) | [Installation](unity/installation.md), [quickstart](unity/quickstart.md), [threading](unity/async-and-threading.md), [session storage](unity/session-storage.md), [mobile](unity/mobile.md), [IL2CPP](unity/il2cpp.md), [building](unity/building-package.md), [troubleshooting](unity/troubleshooting.md) |

A complete WPF sample is in [`src/DotNet/NetPlayLib/ExampleChat`](../src/DotNet/NetPlayLib/ExampleChat).
