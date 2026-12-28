# Solo Match

`matchmaking.Solo` (`SoloMatchClient`): queue alone, against opponents the server picks.

| Method | Meaning |
| --- | --- |
| `ListModesAsync(gameCode)` | Enabled modes |
| `FindAsync(gameCode, mode, region?, userData?)` | Starts a search |
| `CancelAsync(ticketId?)` | Stops it |

```csharp
using NetPlayLib.GameMatchMaking.Solo;

var modes = await matchmaking.Solo.ListModesAsync(gameCode, cancel);
await matchmaking.Solo.FindAsync(gameCode, modes[0].ModeId, cancellationToken: cancel);

await foreach (var message in matchmaking.ReadEventsAsync(cancel))
{
    switch (message)
    {
        case MatchQueued queued:
            ShowSearching(queued.MaxWaitSec);   // 0 means no limit
            break;
        case MatchFound match:
            await PlayAsync(match, cancel);
            return;
        case MatchFailed failed:
            ShowError(failed.ErrorCode);
            return;
        case MatchCanceled:
            return;
    }
}
```

## Things to plan for

- One search per connection, and one per player per game.
- A cancel can lose the race against a match: you then get `TICKET_NOT_FOUND` and `MatchFound`.
- `MaxWaitSec` is for your progress display; the server decides when the search ends.
