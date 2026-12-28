# Events

`ReadEventsAsync` yields `RelayEvent` records in the order the server sent them. They are in
`NetPlayLib.GameRelay.Events`. [`relay.State`](room-state.md) is already updated when you receive one; it may also
include later events you have not read yet.

| Event | Members | Meaning |
| --- | --- | --- |
| `PeerJoined` | `PeerId`, `PlayerId`, `Team`, `Reason` | A player joined or came back |
| `PeerLeft` | `PeerId`, `Reason` | `disconnected`: the seat is still reserved. Otherwise the player is gone |
| `MasterAssigned` | `MasterPeerId`, `Reason` | The room got its first Master |
| `MasterChanged` | `OldMasterPeerId`, `MasterPeerId`, `Reason` | The Master changed |
| `MatchStarted` | `StartedAt` | The match started. The last player to join a matched game sees `Stage == in_match` instead |
| `RoomLockChanged` | `Locked`, `MasterPeerId` | Locked or unlocked |
| `InviteCodeChanged` | `InviteCode` | New invite code (secret) |
| `UserDataChanged` | `PlayerId`, `UserData`, `ErrorCode` | A player's user data. `UserData` is `null` when it did not fit in a frame |
| `GameMessage` | `SenderPeerId`, `Kind`, `Payload` | [Game bytes](messaging.md) |
| `ChatMessage` | `SenderPeerId`, `Scope`, `Message` | Chat |
| `Kicked` | `MasterPeerId`, `Reason` | You were removed |
| `RoomClosed` | `Reason` | The room ended |
| `RelayProtocolError` | `Action`, `ErrorCode`, `ErrorMessage` | A refused game frame or ping. The connection stays open |
| `UnknownRelayEvent` | `Opcode`, `Data` | From a newer server. Ignore it |

`UserData` and `Data` are `JsonElement` in the .NET 10 build and `JToken` in the netstandard2.1 build.

`PeerId` identifies a seat in this room. It is unrelated to the Matchmaking user ID (`PlayerId`).

## How the stream ends

| Cause | `ReadEventsAsync` |
| --- | --- |
| You call `LeaveAsync` or `DisposeAsync` | Completes |
| Room closed, kicked, server stop, network drop | Throws [`RelayClosedException`](errors.md) |
| Invalid data from the server | Throws `InvalidDataException` |
| You read too slowly (`EventCapacity` full) | Throws `IOException` |
| Your token is canceled | Throws `OperationCanceledException` |

Without `await`, `TryReadEventsAsync(handler)` calls the handler for each event and returns a `RelayResult` instead
of throwing.

Reason texts, chat and payloads come from other players: sanitize them before showing them. `ToString()` of events
that carry secrets or player data returns only the type name.
