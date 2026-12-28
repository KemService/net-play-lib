# Matchmaking errors

| Exception | Meaning |
| --- | --- |
| `MatchmakingException` | The server rejected a command: `Action`, `ErrorCode` |
| `TimeoutException` | No answer within `RequestTimeout`, or the server stopped responding |
| `IOException`, `WebSocketException` | The connection is closed or failed |
| `InvalidDataException` | Invalid data from the server |

Match on `ErrorCode`. Failures that happen later arrive as events: `MatchFailed`, `CustomMatchStartFailed`,
`TeamSnapshot.StartError`. Every command has a `Try...` form returning `NetPlayResult`.

## General

| `ErrorCode` | What to do |
| --- | --- |
| `INVALID_TOKEN` | Sign in again, then reconnect. The server disconnects |
| `USER_BANNED`, `ACCOUNT_ARCHIVED` | Show the message; do not reconnect |
| `RATE_LIMITED` | Back off for a minute (10 requests per player per minute by default) |
| `GAME_NOT_FOUND`, `GAME_DISABLED` | Check the game code, or show it as unavailable |
| `INVALID_MODE` | Refresh your mode list |
| `INVALID_REQUEST` | Check arguments, for example missing `userData` with authentication disabled |
| `INTERNAL_ERROR` | Retry with backoff |

## Solo

| `ErrorCode` | Meaning |
| --- | --- |
| `ALREADY_IN_QUEUE` | A search or room already exists for this player |
| `TICKET_NOT_FOUND` | Nothing to cancel, or the match was found first |
| `QUEUE_TIMEOUT` | Waited too long |
| `NO_SERVER_AVAILABLE` | No game server accepted the match |

## Team

`ALREADY_WAITING`, `TEAM_MATCH_BUSY`, `TEAM_MATCH_UNAVAILABLE`, `TEAM_MATCH_FULL`, `TEAM_MATCH_ALREADY_JOINED`,
`TEAM_MATCH_IN_PROGRESS`, `TEAM_MATCH_LEADER_REQUIRED`, `INVALID_TEAM_MATCH_MEMBER`,
`TEAM_MATCH_CONDITIONS_NOT_MET`, `TEAM_MATCH_READY_EXPIRED`.

## Custom

`CUSTOM_MATCH_DISABLED`, `ALREADY_WAITING`, `CUSTOM_MATCH_UNAVAILABLE`, `CUSTOM_MATCH_FULL`, `CUSTOM_MATCH_BUSY`,
`CUSTOM_MATCH_IN_PROGRESS`, `CUSTOM_MATCH_HOST_REQUIRED`, `INVALID_CUSTOM_MATCH_MEMBER`,
`CUSTOM_MATCH_TEAM_UNAVAILABLE`, `CUSTOM_MATCH_BOTS_DISABLED`, `CUSTOM_MATCH_START_CONDITIONS_NOT_MET`,
`CUSTOM_MATCH_READY_EXPIRED`, `CUSTOM_MATCH_ALLOCATION_UNAVAILABLE`.
