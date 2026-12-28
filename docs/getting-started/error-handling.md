# Error handling

Two styles, for the same operations.

## Exceptions

```csharp
try
{
    await account.LoginAsync(userName, password, cancel);
}
catch (AccountException error) when (error.ErrorCode == "INVALID_CREDENTIALS")
{
    ShowWrongPassword();
}
catch (HttpRequestException)
{
    ShowOffline();
}
```

| Library part | Server refusal |
| --- | --- |
| Account | [`AccountException`](../account/errors.md) |
| Matchmaking | [`MatchmakingException`](../matchmaking/errors.md) |
| Relay | [`RelayException`](../relay/errors.md) |

Match on `ErrorCode`, never on the message.

## Try methods

`Try...` methods return a result instead of throwing: `NetPlayResult` for account and matchmaking, `RelayResult` for
the relay.

```csharp
var result = await account.TryLoginAsync(userName, password, cancel);
if (result.Success)
    Enter(result.Value!);
else if (result.ErrorCode == "INVALID_CREDENTIALS")
    ShowWrongPassword();
```

| Member | Meaning |
| --- | --- |
| `Success` | Whether it worked |
| `Value` | The result (`...Result<T>`) |
| `ErrorCode` | The server's `error_code`, `null` if the failure had none |
| `ErrorMessage`, `Exception` | What the throwing method would have thrown |

A canceled operation also becomes a failed result: check your token.

## Cancellation

Every async method takes a `CancellationToken`. Account requests that change the session are completed once sent,
so local credentials stay correct. Canceling a matchmaking command during its send closes the connection.
