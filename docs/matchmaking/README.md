# Matchmaking

`NetPlayLib.GameMatchMaking.MatchmakingClient` is one connection to a Game Matchmaking Server. It gets you a match,
reported by the [`MatchFound`](events.md#matchfound) event, which you then play on the
[Game Relay Server](../relay/README.md) or your own game logic server.

## Connect

```csharp
var options = new MatchmakingOptions(new Uri("wss://match.example.com/ws/matchmaking"));

// Signed in
await using var matchmaking = await user.ConnectMatchmakingAsync(options, cancel);

// Without an account, when the server has authentication disabled
await using var anonymous = await MatchmakingClient.ConnectAnonymouslyAsync(options, cancel);
```

The URL must be an absolute `ws` or `wss` URL including the path.

| `MatchmakingOptions` | Default | Meaning |
| --- | --- | --- |
| `Endpoint` | constructor | Server URL |
| `HeartbeatInterval` | 10 s | Ping interval. The library pings for you |
| `RequestTimeout` | 15 s | Limit for each command |
| `MaxIncomingMessageBytes` | 1 MiB | Largest message accepted |

## The three flows

| Property | Flow | Page |
| --- | --- | --- |
| `Solo` | Queue alone | [Solo](solo.md) |
| `Team` | Friends queue together | [Team](team.md) |
| `Custom` | Rooms that players create and join | [Custom rooms](custom-rooms.md), [start](custom-match-start.md) |

A connection is in at most one of these at a time.

## Commands and events

A command (`FindAsync`, `CreateAsync`, ...) completes when the server accepts it. **Results and state arrive as
events**, sometimes before the command completes. Start reading events right after connecting and keep one
consumer:

```csharp
await foreach (var message in matchmaking.ReadEventsAsync(cancel))
{
    if (message is MatchFound match)
        await PlayAsync(match, cancel);
}
```

A long `await` inside the loop stops event reading; 1024 unread events close the connection.

## Other members

| Member | Meaning |
| --- | --- |
| `UserId` | The ID Matchmaking authenticated |
| `ListGamesAsync()` | Enabled games: `MatchmakingGame(GameCode, Name)` |
| `Solo/Team/Custom.ListModesAsync(gameCode)` | `MatchmakingMode(ModeId, DisplayName)`. Send `ModeId` |
| `Dispose` / `DisposeAsync` | Closes the connection; pending commands fail with `IOException` |

## Connection loss

The server keeps no session: a dropped connection cancels your search and removes you from your team or room. When
`ReadEventsAsync` throws, connect again with backoff and start over. A match already reported by `MatchFound` is not
affected.

Canceling a command while it is being sent closes the connection.

## User data

`userData` (`JsonElement`, or `JToken` in the netstandard2.1 build) is used only when the server has authentication
disabled, and is then **required** by `Solo.FindAsync`. With authentication enabled the server reads player data from
Account Service and ignores it. Keep it small: the server limits a message to 4096 bytes by default.

See [events](events.md) and [errors](errors.md).
