# Sessions

## Stay signed in

Give `AccountClient` an `ISessionStore`, then restore at startup:

```csharp
User? user = await AccountClient.ContinueSessionAsync(store);
if (user == null)
    ShowSignInScreen();
```

`ContinueSessionAsync(sessionStore, cancellationToken, httpClient?)` returns `null` when nothing is saved or a new
sign-in is required. Network errors are thrown, so you can retry instead of signing the player out.

## ISessionStore

```csharp
public interface ISessionStore
{
    ValueTask<SessionData?> LoadAsync(CancellationToken cancellationToken = default);
    ValueTask SaveAsync(SessionData session, CancellationToken cancellationToken = default);
    ValueTask DeleteAsync(CancellationToken cancellationToken = default);
}
```

`SessionData` holds `AccountServiceUrl`, `AccessToken`, `RefreshToken`, `AccessTokenExpiresAt` and `GuestToken`.
The tokens are secrets: store them in protected storage and never log them. An exception from your store reaches the
caller of the library method. In Unity use [`UnitySessionStore`](../unity/session-storage.md).

A minimal in-memory store:

```csharp
public sealed class MemorySessionStore : ISessionStore
{
    private SessionData? data;

    public ValueTask<SessionData?> LoadAsync(CancellationToken cancellationToken = default) => new(data);

    public ValueTask SaveAsync(SessionData session, CancellationToken cancellationToken = default)
    {
        data = session;
        return default;
    }

    public ValueTask DeleteAsync(CancellationToken cancellationToken = default)
    {
        data = null;
        return default;
    }
}
```

## SavedSession

A saved session you can pass back without handling tokens.

| Member | Meaning |
| --- | --- |
| `SavedSession.LoadAsync(store)` | Reads the store, or `null` |
| `user.SavedSession` | Snapshot of the current session |
| `AccountServiceUrl`, `IsGuest` | Where it belongs; whether it can sign a guest back in |

## Manage devices

`user.Sessions` (`SessionClient`):

| Method | Meaning |
| --- | --- |
| `ListAsync()` | `SessionInfo`: `Id`, `Ip`, `UserAgent`, `CreatedAt`, `LastUsedAt`, `ExpiresAt`, `Current` |
| `RevokeAsync(sessionId)` | Ends one session. Ending the current one signs this `User` out |
| `RevokeOthersAsync()` | Ends all other sessions |
