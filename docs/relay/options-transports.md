# Options and transports

## RelayOptions

```csharp
var options = new RelayOptions(new Uri("wss://relay.example.com/ws"))
{
    RequestTimeout = TimeSpan.FromSeconds(10),
};
```

| Property | Default | Meaning |
| --- | --- | --- |
| `Endpoint` | constructor | Server URL. The scheme selects the transport |
| `RequestTimeout` | 10 s | Limit for connecting and for each command |
| `KeepAliveInterval` | 10 s | How often the connection is kept alive |
| `KeepAliveTimeout` | 20 s | Unanswered keepalive limit. On TCP and KCP the connection drops when nothing arrives for `KeepAliveInterval + KeepAliveTimeout`, which must exceed the server's 15 s |
| `MaxPacketSizeBytes` | 65536 | Largest frame. Use the value from [`GetProtocolsAsync`](http.md) |
| `EventCapacity` | 1024 | Events waiting to be read before the connection is closed |

Invalid values are reported when joining (`ArgumentOutOfRangeException`). Each duration must be above zero and at
most one day.

## Transports

| Endpoint | Transport | Encrypted | Default port |
| --- | --- | --- | --- |
| `ws://host:port/ws` | WebSocket | No | 7780 |
| `wss://host:port/ws` | WebSocket over TLS (proxy) | Yes | your proxy |
| `tcp://host:port` | TCP | No | 7777 |
| `tcps://host:port` | TCP over TLS (proxy) | Yes | your proxy |
| `kcp://host:port` | KCP over UDP | No | 7779 |

Start with WebSocket. KCP retransmits sooner on lossy networks, uses more bandwidth and is not encrypted. TCP and
KCP are off by default on the server.

All transports share rooms, so players on different transports can play together.

Ask the server which transports accept connections right now instead of assuming them:

```csharp
using var http = new RelayHttpClient(new Uri("https://relay.example.com"));
var protocols = await http.GetProtocolsAsync();
var endpoint = protocols.GetWebSocketEndpoint("relay.example.com")
    ?? protocols.GetKcpEndpoint("relay.example.com");
```

Each `Get...Endpoint(host)` returns `null` when that transport is off. The list can be empty. When a connection
fails, request it again and try another listed transport.
