# Team Match

`matchmaking.Team` (`TeamMatchClient`): gather friends, confirm everyone is ready, queue together.

| Method | Who | Meaning |
| --- | --- | --- |
| `ListModesAsync(gameCode)` | Anyone | Enabled modes |
| `CreateAsync(gameCode, mode, region?, userData?)` | Becomes leader | Creates a team |
| `JoinAsync(gameCode, inviteCode, userData?)` | Friend | Joins by code |
| `FindAsync(gameCode)` | Leader | Opens a ready check |
| `SetReadyAsync(gameCode, readyId, ready)` | Every member | Answers it |
| `CancelAsync(gameCode)` | Anyone | Cancels the ready check or search |
| `RotateInviteCodeAsync(gameCode)` | Leader | New code, arrives as `TeamInvite` |
| `KickMemberAsync(gameCode, memberId)` | Leader | Removes a member |
| `ReturnAsync(gameCode)` | Member | "I am back" after a match |
| `LeaveAsync(gameCode)` | Anyone | Leaves |

## Flow

1. The leader creates the team and gets `TeamInvite` and `TeamSnapshot`.
2. Friends join with the code.
3. The leader calls `FindAsync`. Everyone gets a `TeamSnapshot` with a `ReadyId`.
4. Each member, leader included, answers. The last acceptance starts the search.
5. Each member receives `MatchQueued`, then `MatchFound` or `MatchFailed`.

```csharp
using NetPlayLib.GameMatchMaking.Solo;
using NetPlayLib.GameMatchMaking.Team;

var answeredReadyId = "";

await foreach (var message in matchmaking.ReadEventsAsync(cancel))
{
    switch (message)
    {
        case TeamInvite invite:
            ShowInviteCode(invite.InviteCode);
            break;
        case TeamSnapshot team:
            ShowTeam(team.Members);
            if (team.ReadyId.Length > 0 && team.ReadyDeadline > 0 && team.ReadyId != answeredReadyId)
            {
                answeredReadyId = team.ReadyId;
                await matchmaking.Team.SetReadyAsync(gameCode, team.ReadyId, true, cancel);
            }
            break;
        case MatchFound match:
            await PlayAsync(match, cancel);
            break;
        case TeamLeft:
            return;
    }
}
```

In a real game ask the player before answering.

## TeamSnapshot

The whole team as you see it; replace your view with each one.

| Member | Meaning |
| --- | --- |
| `Members` | `TeamMember(MemberId, Ready, Away)` |
| `YouIndex`, `LeaderIndex` | Positions in `Members` |
| `State`, `Searching`, `InMatch` | Current state |
| `ReadyId`, `ReadyDeadline` | Current ready check (Unix ms, 0 when none) |
| `ExpiresAt`, `ReturnBy` | Deadlines (Unix ms, 0 when none) |
| `InviteCode` | When you may see it. Secret |
| `StartError` | `error_code` of a search that failed to start |

## After the match

The team stays `in_match` until the game server ends the match, and every member is `Away`. Keep the connection open,
or you leave the team. Call `ReturnAsync`, or `LeaveAsync` to play elsewhere. Members who have not returned by
`ReturnBy` are removed.
