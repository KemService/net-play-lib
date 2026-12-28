# Mobile

## Backgrounding

An app in the background often loses its connections.

- **Relay:** the event loop throws `RelayClosedException`. When `CanReconnect` is true, call
  `RelayClient.ReconnectAsync` with `relay.State.ReconnectToken`. See [reconnect](../relay/reconnect.md).
- **Matchmaking:** the event loop ends or throws. Connect again with `ConnectMatchmakingAsync`. See
  [matchmaking](../matchmaking/README.md).

```csharp
try
{
    await foreach (var message in relay.ReadEventsAsync(cancel))
        Handle(message);
}
catch (RelayClosedException closed) when (closed.CanReconnect)
{
    var result = await RelayClient.TryReconnectAsync(options, relay.State.ReconnectToken, cancel);
}
```

Retry for about a minute: the server may not have noticed the drop yet.

Before the match starts a dropped seat is kept for a short grace period only (15 seconds by default).

## App killed by the system

To rejoin after a restart, save the reconnect token and relay endpoint in protected storage when you join. See
[reconnect](../relay/reconnect.md). `UnitySessionStore` stores only the account session.

## Restored or replaced devices

See [session storage](session-storage.md): a restored backup cannot be decrypted on another device.

## Network security

Use `https` and `wss`. Plain `tcp`, `kcp`, `ws` and `http` are not encrypted.

On Android, set **Player → Internet Access** to **Require**.
