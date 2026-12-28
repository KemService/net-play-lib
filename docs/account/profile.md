# Profile and account deletion

## Profile

`user.Profile` (`ProfileClient`):

| Method | Returns / effect |
| --- | --- |
| `GetAsync()` | `ProfileData`: `Id`, `Username`, `DisplayName`, `Email`, `CreatedAt`, `EmailVerified`, `IsGuest` |
| `UpdateAsync(update, currentPassword?)` | Changes what `ProfileUpdate(DisplayName, Email)` sets; returns the profile |
| `RequestEmailVerificationAsync(currentPassword?)` | Emails a code |
| `VerifyEmailAsync(code)` | Verifies the email |

```csharp
var profile = await user.Profile.UpdateAsync(new ProfileUpdate(DisplayName: "Alex"));
```

Leave a `ProfileUpdate` value `null` to keep it. Pass `currentPassword` when the server asks for it. A player without
a verified email cannot recover a lost password.

## Delete the account

App stores require this.

```csharp
AccountDeletionResult result = await user.RequestDeletionAsync(currentPassword: password);
```

`RequestDeletionAsync(currentPassword?, provider?, token?, authorizationCode?)`: give the proof that matches the
account.

| Account | Proof |
| --- | --- |
| Password | `currentPassword` |
| Social | `provider` and a fresh `token`; `authorizationCode` revokes Sign in with Apple |
| Guest | Nothing to pass: the saved guest credential is used |

The result has `ArchivedAt`, `DeletableAt` and `AppleRevoked`. The `User` is signed out afterwards.
