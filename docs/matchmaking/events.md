# Events

`ReadEventsAsync` yields `MatchmakingEvent` records in server order.

| Namespace (`NetPlayLib.GameMatchMaking` +) | Events |
| --- | --- |
| (none) | `MatchmakingEvent`, `MatchFound`, `MatchmakingProtocolError`, `UnknownMatchmakingEvent` |
| `.Solo` | `MatchQueued`, `MatchCanceled`, `MatchFailed` (Team Match sends them too) |
| `.Team` | `TeamSnapshot`, `TeamInvite`, `TeamLeft` |
| `.Custom` | `CustomRoomSnapshot`, `CustomRoomInvite`, `CustomRoomLeft`, `CustomMatchStartFailed` |

| Event | Members | From |
| --- | --- | --- |
| `MatchQueued` | `TicketId`, `GameCode`, `Mode`, `Region`, `MaxWaitSec`, `QueuedAt` (Unix s) | Solo, Team |
| `MatchCanceled` | `TicketId`, `Reason` | Solo, Team |
| `MatchFailed` | `TicketId`, `ErrorCode`, `ErrorMessage` | Solo, Team |
| `MatchFound` | [below](#matchfound) | All |
| `TeamSnapshot` | [see Team](team.md#teamsnapshot) | Team |
| `TeamInvite` | `InviteCode` | Team |
| `TeamLeft` | `Reason` (`null` when you left on purpose) | Team |
| `CustomRoomSnapshot` | [see rooms](custom-rooms.md#customroomsnapshot) | Custom |
| `CustomRoomInvite` | `CustomMatchId`, `InviteCode` | Custom |
| `CustomRoomLeft` | `CustomMatchId`, `Reason` | Custom |
| `CustomMatchStartFailed` | `CustomMatchId`, `ErrorCode`, `ErrorMessage` | Custom |
| `MatchmakingProtocolError` | `Action`, `ErrorCode`, `ErrorMessage` | An error not tied to a command |
| `UnknownMatchmakingEvent` | `Opcode`, `Data` | A newer server. Ignore |

## MatchFound

| Member | Meaning |
| --- | --- |
| `MatchId`, `GameCode`, `Mode`, `Region` | The match |
| `TicketId` / `CustomMatchId` | Set for a queued match / a custom room |
| `ServerId`, `ServerHost`, `ServerPort` | Where to play |
| `JoinToken` | Secret for [`RelayClient.JoinMatchAsync`](../relay/joining.md) |
| `ExpiresAt` | Token expiry (Unix s), or `null` |
| `Team` | Your team |
| `Players` | `MatchPlayer(UserId, Team, IsBot)` |

Join as soon as it arrives.

## How the stream ends

`ReadEventsAsync` completes after you dispose the client. Otherwise it throws `IOException` (closed by the server or
too many unread events), `TimeoutException` (the server stopped responding), `WebSocketException` or
`InvalidDataException`.
