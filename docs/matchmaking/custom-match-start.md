# Custom Match: bots, ready check and start

| Method | Who | Meaning |
| --- | --- | --- |
| `AddBotAsync(gameCode, customMatchId, team?)` | Host | Adds a bot, if the mode allows it |
| `RemoveBotAsync(gameCode, customMatchId, memberId)` | Host | Removes a bot |
| `StartAsync(gameCode, customMatchId)` | Host | Opens a ready check |
| `SetReadyAsync(gameCode, customMatchId, readyId, ready)` | Every human, host included | Answers it |
| `ReturnAsync(gameCode, customMatchId)` | Member | "I am back" after a match |

## Flow

1. The host calls `StartAsync`; everyone gets a snapshot with `State` `ready` and a `ReadyId`.
2. Every human calls `SetReadyAsync` with that `ReadyId`.
3. When all accept, the server allocates a game server and sends `MatchFound` (with `CustomMatchId`).
4. A decline, a timeout or a lost member returns the room to `waiting`.

```csharp
using NetPlayLib.GameMatchMaking.Custom;

var answeredReadyId = "";

await foreach (var message in matchmaking.ReadEventsAsync(cancel))
{
    switch (message)
    {
        case CustomRoomSnapshot room when room.State == "ready" && room.ReadyId != answeredReadyId:
            answeredReadyId = room.ReadyId;
            await matchmaking.Custom.SetReadyAsync(room.GameCode, room.CustomMatchId, room.ReadyId, true, cancel);
            break;
        case CustomMatchStartFailed failed:
            ShowError(failed.ErrorCode);
            break;
        case MatchFound match:
            await PlayAsync(match, cancel);
            break;
        case CustomRoomLeft left:
            Console.WriteLine($"Left the room: {left.Reason}");
            return;
    }
}
```

## Start failures

| `ErrorCode` | Room afterwards |
| --- | --- |
| `CUSTOM_MATCH_ALLOCATION_FAILED` | Back to `waiting`; the host can try again |
| `CUSTOM_MATCH_ALLOCATION_UNKNOWN` | Closed for everyone; create a new room |

## After the match

The room stays `in_match` until the game server ends the match; every human is `Away`. Call `ReturnAsync` or
`LeaveAsync`. Members still away at `ReturnBy` are removed, and the host cannot start while anyone is away.
