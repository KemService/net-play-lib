# HTTP API: RelayHttpClient

`NetPlayLib.GameRelay.Http.RelayHttpClient` talks to the relay's public HTTP API (port 7778 by default).

```csharp
using var http = new RelayHttpClient(new Uri("https://relay.example.com"));
```

The URL must be an absolute `http` or `https` URL. Requests time out after 15 seconds.

| Method | Returns | Throws |
| --- | --- | --- |
| `IsHealthyAsync()` | `bool`: the process answers. Not that it accepts connections | `HttpRequestException` |
| `GetProtocolsAsync()` | `RelayProtocols` | `RelayException`, `HttpRequestException`, `InvalidDataException` |
| `CreateDirectRoomAsync(maxPlayers?)` | `DirectRoom` | `RelayException`, `HttpRequestException`, `InvalidDataException` |

## RelayProtocols

| Member | Meaning |
| --- | --- |
| `DirectRoomsEnabled` | Direct rooms can be created |
| `MatchmakingEnabled` | Matchmaking rooms are served |
| `MaxPacketSizeBytes` | Put it in `RelayOptions.MaxPacketSizeBytes` |
| `Protocols` | `RelayTransport(Name, Path, Port, Secure, Subprotocol)` list |
| `GetWebSocketEndpoint(host)`, `GetTcpEndpoint(host)`, `GetKcpEndpoint(host)` | Endpoint, or `null` when that transport is off |

## DirectRoom

`RoomId`, `InviteCode` (secret), `JoinToken` (secret), `TokenTtlSeconds`. See [Direct rooms](direct-rooms.md).

Room creation errors include `DIRECT_ROOMS_DISABLED`, `SERVER_FULL` and `RATE_LIMITED`.
