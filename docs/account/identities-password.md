# Identities and password

## Identities

`user.Identities` (`IdentityClient`):

| Method | Effect |
| --- | --- |
| `GetAsync()` | `IdentityInfo`: `HasPassword`, `Providers`, `IsGuest` |
| `LinkAsync(provider, token, currentPassword?)` | Links `google`, `facebook` or `apple`. A guest becomes a regular account |
| `UnlinkAsync(provider, currentPassword?)` | Removes a provider |

```csharp
var identity = await user.Identities.GetAsync();
if (identity.IsGuest)
    await user.Identities.LinkAsync("google", idToken);
```

`IDENTITY_IN_USE` means that social account already has its own player; accounts cannot be merged.
`LAST_LOGIN_METHOD` means you must set a password before unlinking.

## Password

`user.Password` (`PasswordClient`):

| Method | Effect |
| --- | --- |
| `ChangeAsync(currentPassword, newPassword)` | Changes the password |
| `SetAsync(newPassword)` | Sets a password on an account that has none |

Passwords are 8 to 128 characters. For guests use [`UpgradeGuestAsync`](sign-in.md#upgrade-a-guest), which can also
choose the user name.
