# Master actions

The Master is the one player with authority. Check `relay.State.IsMaster` before these calls. A non-Master gets
`NOT_MASTER`, and is disconnected after five of them by default.

| Method | Effect | Direct | Matchmaking |
| --- | --- | --- | --- |
| `StartMatchAsync()` | Starts the match | Yes | No (starts by itself) |
| `LockRoomAsync()` / `UnlockRoomAsync()` | Refuses or allows new guests | Yes | Yes |
| `KickAsync(targetPeerId, reason?)` | Removes a player. `reason` up to 256 UTF-8 bytes | Yes | Yes |
| `CloseRoomAsync()` | Ends the room for everyone | Yes | Yes |
| `RotateInviteCodeAsync()` | Returns a new invite code | Yes, before start | No |
| `UpdateUserDataAsync(playerId, userData)` | Replaces one player's whole user data | No | Yes |
| `SendToPeerAsync`, `BroadcastAsync`, `MulticastAsync` | [Send game bytes](messaging.md) | Yes | Yes |

All commands wait for the server and throw `RelayException` on refusal. A method used in the wrong room kind throws
`MODE_NOT_ALLOWED`.

## User data

`playerId` is the Matchmaking user ID (`RoomPlayer.PlayerId`), not the `PeerId`. The value must be a JSON object, and
the whole object is replaced. Send final values before `CloseRoomAsync`.

```csharp
// .NET 10 build
using var document = JsonDocument.Parse("""{ "level": 2 }""");
await relay.UpdateUserDataAsync(playerId, document.RootElement, cancel);
```

```csharp
// netstandard2.1 / Unity build
await relay.UpdateUserDataAsync(playerId, new JObject { ["level"] = 2 }, cancel);
```

## Master migration

The role moves when the Master leaves, is removed or does not reconnect in time; everyone gets `MasterChanged`. The
relay keeps no game state, so:

- Broadcast enough state that any player can continue.
- When you become Master, send a full state.
- In a Matchmaking room, never assume who the first Master is.
