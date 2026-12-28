# Profile and account deletion

## Profile

`user.Profile` (`ProfileClient`):

| Method | Returns / effect |
| --- | --- |
| `GetAsync()` | `ProfileData`: `Id`, `Username`, `DisplayName`, `Email`, `CreatedAt`, `EmailVerified`, `IsGuest` |
| `UpdateAsync(update, currentPassword?)` | Changes what `ProfileUpdate(DisplayName, Email)` sets; returns the profile |
| `GetAvatarAsync()` | The avatar as JPEG bytes, or `null` when there is none |
| `SetAvatarAsync(image)` | Uploads a JPEG or PNG file, replacing the current avatar |
| `RemoveAvatarAsync()` | Removes the avatar |
| `RequestEmailVerificationAsync(currentPassword?)` | Emails a code |
| `VerifyEmailAsync(code)` | Verifies the email |

```csharp
var profile = await user.Profile.UpdateAsync(new ProfileUpdate(DisplayName: "Alex"));
```

Leave a `ProfileUpdate` value `null` to keep it. Pass `currentPassword` when the server asks for it. A player without
a verified email cannot recover a lost password.

## Avatar

```csharp
await user.Profile.SetAvatarAsync(await File.ReadAllBytesAsync("me.png"));

byte[]? jpeg = await user.Profile.GetAvatarAsync();   // null: show a default picture
```

- Upload at most 2 MB and 2048×2048 pixels, 20 times per hour. Rejected images count too.
- The server stores a JPEG that fits within 256×256 pixels. Proportions are kept, so it may not be square, and
  transparent areas become white.
- EXIF orientation is ignored: rotate photos upright before uploading.
- Keep the image in memory and download it again only after it changes.
- Only the signed-in player's own avatar can be read. To show it to others, send it through your game, as
  ExampleChat does with private relay messages. Treat a received image as untrusted: limit its size before decoding.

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
