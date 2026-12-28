# Concepts

```
AccountClient ── sign in ──▶ User ── ConnectMatchmakingAsync ──▶ MatchmakingClient
                                                                       │ MatchFound
                                                                       ▼
                                                    RelayClient.JoinMatchAsync(JoinToken)
```

| Service | Client | Transport |
| --- | --- | --- |
| Account Service | `AccountClient`, `User` | HTTP |
| Game Matchmaking Server | `MatchmakingClient` | WebSocket |
| Game Relay Server | `RelayClient`, `RelayHttpClient` | WebSocket, TCP or KCP; HTTP |

The relay does not need an account: a Direct room can be used on its own.

## Your app supplies the configuration

The libraries contain no URLs, hosts, ports or game codes. Pass them in; you can talk to several environments or
relays at once.

## Events

Matchmaking and relay connections push events. Read them with `await foreach` over `ReadEventsAsync`, one consumer
per connection, for as long as the connection is open. Events that are not read fill a queue and close the
connection.

## Commands

A command completes when the server accepts it and throws when the server refuses. The resulting state arrives as
events.

## Lifetime

Dispose `MatchmakingClient` and `RelayClient` (`await using`). `User` needs no disposal. For a relay seat,
`DisposeAsync` keeps the seat for a reconnect and `LeaveAsync` gives it up.

## Sync and async

Operations have an `...Async` form and a blocking form. The blocking form suits console tools; games and UI apps
should use `...Async`.
