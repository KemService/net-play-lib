# Account Service

`NetPlayLib.AccountService.AccountClient` signs players in. Signing in returns a `NetPlayLib.User`, and everything
about the signed-in account hangs off that object.

```csharp
var account = new AccountClient(new Uri("https://account.example.com"), sessionStore);
User user = await account.LoginAsync(userName, password);

var profile = await user.Profile.GetAsync();
```

## Namespaces

`AccountClient` is in `NetPlayLib.AccountService`. Result types live next to their client: `.Session`, `.Profile`,
`.GameData`, `.Games`, `.Bans`, `.Identity`, `.Password`.

## AccountClient

| Member | Meaning |
| --- | --- |
| `AccountClient(accountServiceUrl, sessionStore?, httpClient?)` | Absolute `http`/`https` URL without user info, query or fragment |
| `AccountClient(saved, sessionStore?, httpClient?)` | For the service a `SavedSession` belongs to |
| `AccountServiceUrl` | The URL, ending with a slash |
| `CheckHealthAsync()` | Status text of the service |

Without a session store the session lives only as long as the `User` object. Your own `HttpClient` replaces the
default one, which does not follow redirects.

## User

| Member | Page |
| --- | --- |
| `Profile` | [Profile and deletion](profile.md) |
| `Password`, `Identities` | [Identities and password](identities-password.md) |
| `Sessions`, `SavedSession` | [Sessions](sessions.md) |
| `GameData` | [Game data](game-data.md) |
| `Games`, `Bans` | [Games and bans](games-bans.md) |
| `LogoutAsync`, `UpgradeGuestAsync` | [Signing in](sign-in.md) |
| `RequestDeletionAsync` | [Profile and deletion](profile.md) |
| `ConnectMatchmakingAsync` | [Matchmaking](../matchmaking/README.md) |
| `AccountServiceUrl`, `IsGuest`, `SessionStatus` | below |

## Session status

The library refreshes the access token when needed and saves the new tokens in the session store.

| `AccountSessionStatus` | Meaning |
| --- | --- |
| `SignedIn` | Usable |
| `SignedOut` | Signed out, the current session revoked, or deletion requested |
| `AuthenticationRequired` | The server no longer accepts the session: sign in again |

After an `INVALID_TOKEN` error check `user.SessionStatus`.

See also [errors](errors.md).
