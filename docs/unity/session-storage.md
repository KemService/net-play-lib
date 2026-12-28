# Session storage

`NetPlayLib.UnitySupport.UnitySessionStore` is an [`ISessionStore`](../account/sessions.md) that saves to
`Application.persistentDataPath/NetPlayLib`.

```csharp
var store = new UnitySessionStore();                  // main thread only
var user = await AccountClient.ContinueSessionAsync(store);
```

| Member | Meaning |
| --- | --- |
| `UnitySessionStore(profile = "default")` | One instance per profile. The profile must be a valid file name |
| `Guest` | Reads the saved guest, for `SavedSession.LoadAsync` |
| `HasGuest` | Whether a guest is saved |
| `ForgetGuest()` | Deletes the saved guest |
| `LoadAsync`, `SaveAsync`, `DeleteAsync` | Used by the library |

## Guests

The server returns a guest token only once. The store keeps it in a separate file, so signing in to another account,
or signing out, does not lose the guest.

```csharp
var account = new AccountClient(accountUrl, store);
var guest = await SavedSession.LoadAsync(store.Guest);
var user = guest != null
    ? await account.LoginGuestAsync(guest)
    : await account.RegisterGuestAsync();
```

Call `ForgetGuest()` after the guest is upgraded, linked or deleted: the token no longer works.

```csharp
await user.UpgradeGuestAsync(password, userName);
store.ForgetGuest();
```

## Protection and its limits

The files are encrypted with a key derived from `SystemInfo.deviceUniqueIdentifier` and authenticated with an HMAC.
This stops a copied file from working on another device. It does not stop someone who can run code on the device.
For stronger protection implement `ISessionStore` with Keychain or Keystore.

A file that cannot be decrypted, for example after a backup is restored on another device, counts as no session. **A
guest that was never upgraded or linked is then lost.** Encourage players to link an account.

## Multiple accounts

Use a different profile name for each, for example to test two players on one machine:

```csharp
var second = new UnitySessionStore("player2");
```
