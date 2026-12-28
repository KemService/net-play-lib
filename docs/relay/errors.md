# Errors

## Exceptions

| Exception | Meaning |
| --- | --- |
| `RelayException` | The server refused a command or request. `ErrorCode`, and `Action` (`null` for HTTP) |
| `RelayClosedException` (an `IOException`) | The connection ended without you asking. `CloseCode` (`null` for a network failure), `CanReconnect` |
| `TimeoutException` | Connecting, a command or a ping exceeded `RequestTimeout` |
| `IOException`, `SocketException`, `WebSocketException`, `AuthenticationException` | The connection could not be made or is closed |
| `InvalidDataException` | The server sent invalid data |
| `ArgumentException` | Empty token, bad endpoint, or a frame over the size limit |

Match on `ErrorCode`, never on the message.

## Without exceptions

Every operation has a `Try...` form returning `RelayResult` or `RelayResult<T>`:

```csharp
var result = await RelayClient.TryJoinMatchAsync(options, joinToken, cancel);
if (!result.Success)
{
    Console.WriteLine(result.ErrorCode ?? result.ErrorMessage);
    return;
}

await using var relay = result.Value!;
```

`Exception` holds what the throwing method would have thrown, including `OperationCanceledException`.

## error_code

| `ErrorCode` | What to do |
| --- | --- |
| `ROOM_NOT_READY` | Retry after 1 second |
| `SERVICE_UNAVAILABLE`, `RATE_LIMITED`, `SERVER_FULL` | Retry with increasing delay |
| `ROOM_NOT_FOUND`, `ROOM_FULL`, `ROOM_LOCKED`, `MATCH_ALREADY_STARTED`, `DIRECT_ROOMS_DISABLED` | Tell the player; do not retry automatically |
| `INVALID_TOKEN` | Reconnect: retry for a minute. Join: get a new token |
| `TARGET_NOT_FOUND` | The player is gone |
| `NOT_MASTER`, `MODE_NOT_ALLOWED` | Fix the UI state |
| `INVALID_REQUEST`, `INVALID_FRAME`, `PACKET_TOO_LARGE`, `NOT_AUTHENTICATED`, `UNSUPPORTED_VERSION` | A bug or version mismatch |
| `INTERNAL_ERROR` | Report it |

## Close codes

| `CloseCode` | Meaning | `CanReconnect` |
| --- | --- | --- |
| `1000` | Room closed | `false` |
| `1001` | Server stopping | `false` |
| `1008` | Idle, too many violations or dropped frames | `true` |
| `1009` | Frame too large | `true` |
| `4000` | Kicked | `false` |
| `null` | Network failure | `true` |

After `Kicked` or `RoomClosed`, `CanReconnect` is `false` whatever the code.

Never log join tokens, reconnect tokens or invite codes.
