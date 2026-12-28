# Account errors

## Exceptions

| Exception | Meaning |
| --- | --- |
| `AccountException` | The server rejected the request: `StatusCode`, `ErrorCode`, `ErrorData` |
| `GameDataConflictException` | A save was older than the server data: `Current` |
| `HttpRequestException` | The server could not be reached |
| `JsonException` | The response was not as expected |

`ErrorCode` is `HTTP_ERROR` when the response had none. `ErrorData` is a `JsonElement` (.NET 10) or `JToken`
(netstandard2.1). Match on `ErrorCode`; `Message` is for display and logs.

Every operation also has a `Try...` form returning `NetPlayResult` / `NetPlayResult<T>`; see
[error handling](../getting-started/error-handling.md).

## error_code

| `ErrorCode` | What to do |
| --- | --- |
| `VALIDATION_ERROR` | `ErrorData.field` names the invalid field; `avatar` means the image is not JPEG/PNG or is too large |
| `INVALID_REQUEST` | A client bug |
| `INVALID_CODE` | Retype the code or request a new one |
| `INVALID_CREDENTIALS` | Wrong user name, password or guest token |
| `INVALID_TOKEN` | The library already refreshed once. Check `SessionStatus` and sign in again |
| `SOCIAL_TOKEN_INVALID` | Sign in again with the provider SDK |
| `USER_BANNED` | Show the message; `ErrorData` has `reason` and `expires_at` |
| `ACCOUNT_ARCHIVED` | Deletion was requested; send the player to support |
| `PROVIDER_DISABLED` | Hide that sign-in method |
| `GAME_DISABLED` | Show maintenance |
| `NOT_FOUND` | Unknown game, provider or session. A missing avatar is `null`, not an error |
| `USERNAME_TAKEN`, `EMAIL_TAKEN` | Ask for another |
| `IDENTITY_IN_USE`, `PROVIDER_ALREADY_LINKED`, `LAST_LOGIN_METHOD` | See [identities](identities-password.md) |
| `DATA_CONFLICT` | [Merge and save again](game-data.md) |
| `RATE_LIMITED` | Wait; never retry in a tight loop |
| `INTERNAL_ERROR`, `SERVICE_UNAVAILABLE` | Retry later with a growing delay |
