# Games and bans

## Games

`user.Games` (`GamesClient`):

| Method | Returns |
| --- | --- |
| `ListAsync()` | `GameInfo(Code, Name)` list |
| `ListPlayedAsync()` | `PlayedGame(Code, Name, Active, LastSavedAt)` list: games with saved data |
| `HasPlayedAsync(gameCode)` | `bool` |

## Bans

`user.Bans` (`BanClient`):

| Method | Returns |
| --- | --- |
| `ListAsync()` | `BanList(Account, Games)`: `AccountBan(Reason, ExpiresAt)` or `null`, and `GameBan(GameCode, Name, Reason, ExpiresAt)` |
| `GetStatusAsync(gameCode?)` | `BanStatus(Banned, Ban)`, `Ban` is `BanDetail(Scope, Reason, ExpiresAt)` |

`ExpiresAt == null` means the ban does not expire. Without `gameCode` only the account is checked.

```csharp
var status = await user.Bans.GetStatusAsync(gameCode);
if (status.Banned)
    ShowBanned(status.Ban!.Reason, status.Ban.ExpiresAt);
```
