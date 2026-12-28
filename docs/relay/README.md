# Game Relay

`NetPlayLib.GameRelay.RelayClient` is one seat in a room on a Game Relay Server. The relay forwards your game
bytes and reports room events. It does not run game rules: one player, the **Master**, has authority and runs
your game logic.

## Room kinds

| | Matchmaking room | Direct room |
| --- | --- | --- |
| Created by | Game Matchmaking Server | Your game, with [`RelayHttpClient`](http.md) |
| Join with | `MatchFound.JoinToken` | `DirectRoom.JoinToken` (creator) or the invite code (guests) |
| Match starts | When every human player has joined | When the Master calls `StartMatchAsync` |
| `RoomPlayer.PlayerId` / `Team` | Set | `null` |
| User data | Yes | No |

## Seat lifecycle

1. Join with one of the [join methods](joining.md). The result already holds the [room state](room-state.md).
2. Read [events](events.md) with `ReadEventsAsync`, and [send messages](messaging.md).
3. End with `LeaveAsync` (give up the seat) or `DisposeAsync` (keep it for a [reconnect](reconnect.md)).

## Pages

| Page | Content |
| --- | --- |
| [Quickstart](quickstart.md) | Join a matched game and exchange messages |
| [Options and transports](options-transports.md) | `RelayOptions`, WebSocket, TCP, KCP, limits |
| [Joining and leaving](joining.md) | The join methods, `LeaveAsync`, `DisposeAsync` |
| [Direct rooms](direct-rooms.md) | Play with friends using an invite code |
| [Reconnect](reconnect.md) | Get your seat back after a drop |
| [Messaging](messaging.md) | Game bytes, chat, ping |
| [Master actions](master.md) | Start, lock, kick, close, user data |
| [Events](events.md) | Every `RelayEvent` |
| [Room state](room-state.md) | `RoomState` and `RoomPlayer` |
| [HTTP API](http.md) | `RelayHttpClient` |
| [Errors](errors.md) | Exceptions, `error_code`, close codes |

Use several relays by creating one `RelayOptions` per server. The library contains no hosts or ports.
