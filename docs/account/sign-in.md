# Signing in

All sign-in methods are on `AccountClient` and return a `User`.

| Method | Use |
| --- | --- |
| `RegisterAsync(userName, password, displayName?, email?)` | Create an account |
| `LoginAsync(userName, password)` | Sign in |
| `RegisterGuestAsync(displayName?)` | Create a guest |
| `LoginGuestAsync(saved)` | Sign back in to a saved guest |
| `LoginSocialAsync(provider, token, displayName?)` | Returns `(User User, bool Created)` |

Field rules: user name 3 to 32 characters of `a-z 0-9 _ .` (stored lowercase), password 8 to 128 characters,
display name up to 64 characters.

## Social sign-in

`provider` is `google`, `facebook` or `apple`. Get `token` from that provider's SDK: an ID token for Google, an
identity token for Apple, an access token (or iOS Limited Login authentication token) for Facebook. Send
`displayName` for Apple, whose token has no name.

```csharp
var (user, created) = await account.LoginSocialAsync("google", idToken);
```

## Guests

Guest sign-in is off by default on the server. Until the operator enables it, creating a guest fails with
`PROVIDER_DISABLED`.

A guest can return only with its saved guest credential, so give `AccountClient` a session store.

```csharp
var account = new AccountClient(url, store);
var saved = await SavedSession.LoadAsync(store);
var user = saved is { IsGuest: true }
    ? await account.LoginGuestAsync(saved)
    : await account.RegisterGuestAsync();
```

A store that keeps one session loses the guest credential when another account signs in. Keep it apart, as
[`UnitySessionStore`](../unity/session-storage.md) does.

## Upgrade a guest

```csharp
await user.UpgradeGuestAsync(newPassword, userName);
```

The player keeps the same ID and data. Linking a social provider also upgrades a guest. Calling this on a regular
account throws `InvalidOperationException`.

## Sign out

```csharp
await user.LogoutAsync();
```

Local credentials are removed even when the server cannot be reached.

## Forgotten password

```csharp
await account.RequestPasswordResetAsync(email);          // success does not say whether an email was sent
await account.ResetPasswordAsync(email, code, newPassword);
```

The code has 6 digits. Only a verified email can recover a password.
