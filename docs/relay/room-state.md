# Room state

`relay.State` is an immutable `RoomState`. The client replaces it as events arrive, so read `relay.State` again
instead of keeping a copy.

| Member | Type | Meaning |
| --- | --- | --- |
| `RoomId` | `string` | The room |
| `RoomType` | `string` | `RoomType.Direct` (`direct`) or `RoomType.Matchmaking` (`matchmaking`) |
| `Stage` | `string` | `RoomStage.WaitingForPlayers` or `RoomStage.InMatch` |
| `PeerId` | `ushort` | Your seat |
| `MasterPeerId` | `ushort?` | The Master, `null` while there is none |
| `IsMaster` | `bool` | Whether you are the Master |
| `Players` | `IReadOnlyList<RoomPlayer>` | Seats |
| `Locked` | `bool` | New guests are refused |
| `StartDeadlineAt` | `DateTimeOffset?` | The match must start before this |
| `StartedAt` | `DateTimeOffset?` | When it started |
| `InviteCode` | `string?` | When you may see it. Secret. `null` after the start |
| `ReconnectToken` | `string` | For [reconnect](reconnect.md). Secret |
| `UserData` | dictionary by player ID | User data of joined players |

`RoomPlayer`: `PeerId`, `PlayerId` (`null` in Direct rooms), `Team` (`null` in Direct rooms), `Connected`.

```csharp
foreach (var player in relay.State.Players)
    Console.WriteLine($"{player.PeerId} team={player.Team} connected={player.Connected}");
```
