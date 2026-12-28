# Joining and leaving

Each join method opens a connection, authenticates and returns a `RelayClient`. There is no separate connect step.

| Method | Credential | Use it to |
| --- | --- | --- |
| `JoinMatchAsync(options, joinToken)` | `MatchFound.JoinToken` | Join a matched game |
| `JoinDirectMasterAsync(options, joinToken)` | `DirectRoom.JoinToken` | Join the room you created |
| `JoinDirectGuestAsync(options, inviteCode)` | Invite code | Join a friend's room |
| `ReconnectAsync(options, reconnectToken)` | `State.ReconnectToken` | [Take your seat back](reconnect.md) |

All take an optional `CancellationToken`. Join tokens are single-use and expire (60 s by default).

```csharp
RelayClient relay;
try
{
    relay = await RelayClient.JoinDirectGuestAsync(options, inviteCode, cancel);
}
catch (RelayException error) when (error.ErrorCode == "ROOM_NOT_READY")
{
    // The creator has not joined yet. Retry after a second.
}
```

## Ending a seat

| Call | Before the match | During the match |
| --- | --- | --- |
| `LeaveAsync()` | The seat is freed at once | Kept until the room closes |
| `DisposeAsync()` | Kept for a grace period (15 s by default) | Kept until the room closes |
| Network drop | Kept for a grace period | Kept until the room closes |

- Use `LeaveAsync` when the player leaves a lobby. `await using` alone keeps the seat for the grace period.
- To offer "Rejoin" after leaving a match, save `State.ReconnectToken` before leaving.
- A room with nobody connected and nobody in a grace period is closed.
- After a kick or a closed room the seat is gone.

Both calls end `ReadEventsAsync` normally, without an exception.

See [errors](errors.md) for everything a join can throw.
