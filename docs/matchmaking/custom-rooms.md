# Custom Match rooms

`matchmaking.Custom` (`CustomMatchClient`): rooms where players choose teams and the host starts.

## Find or create

| Method | Meaning |
| --- | --- |
| `ListModesAsync(gameCode)` | Enabled modes |
| `CreateAsync(gameCode, mode, isPublic?, region?, userData?)` | Creates a room; private unless `isPublic` |
| `ListPublicRoomsAsync(gameCode, page?, pageSize?)` | `CustomRoomList(GameCode, Page, PageSize, Total, Items)` of `CustomRoomSummary(CustomMatchId, Mode, Region, MemberCount, Capacity)`; page from 1, size up to 100 |
| `JoinPublicRoomAsync(gameCode, customMatchId, userData?)` | Joins a listed room |
| `JoinByInviteAsync(gameCode, inviteCode, userData?)` | Joins by code |
| `LeaveAsync(gameCode, customMatchId)` | Leaves |

```csharp
await matchmaking.Custom.CreateAsync(gameCode, mode, isPublic: true, cancellationToken: cancel);

var list = await matchmaking.Custom.ListPublicRoomsAsync(gameCode, cancellationToken: cancel);
foreach (var room in list.Items)
    Console.WriteLine($"{room.CustomMatchId} {room.MemberCount}/{room.Capacity}");
```

The room you are in arrives as `CustomRoomSnapshot` events; the invite code as `CustomRoomInvite`.

## Manage

| Method | Who | Meaning |
| --- | --- | --- |
| `ChangeTeamAsync(gameCode, customMatchId, team)` | Anyone | Move to another team |
| `KickMemberAsync(gameCode, customMatchId, memberId)` | Host | Remove a human member |
| `RotateInviteCodeAsync(gameCode, customMatchId)` | Host | New invite code |

Then see [bots, ready check and start](custom-match-start.md).

## CustomRoomSnapshot

The whole room; replace your view with each one.

| Member | Meaning |
| --- | --- |
| `GameCode`, `CustomMatchId`, `Mode`, `Region`, `Public` | The room |
| `HostId` | Compare with `matchmaking.UserId` to know whether you host |
| `State` | `waiting`, `ready`, `starting` or `in_match` |
| `Members` | `CustomRoomMember(MemberId, Team, IsBot, Ready, Away)` |
| `ReadyId`, `ReadyDeadline` | Current ready check |
| `ExpiresAt`, `ReturnBy` | Deadlines (Unix ms, 0 when none) |

## Invite codes

A room code starts with `C` and a team code with `T`, so one "enter code" box can pick the right command. Codes are
per game and secret.
