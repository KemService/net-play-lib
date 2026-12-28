# Reconnect

Your seat can be taken back with `RoomState.ReconnectToken` after a network drop, and during a match also after
leaving. A successful reconnect returns a new `RelayClient` with a fresh state and a **new** token; discard the old
one.

## When to retry

`ReadEventsAsync` throws `RelayClosedException`. `CanReconnect` is `false` after a kick, a closed room or a
stopping server.

`INVALID_TOKEN` can also mean the server has not noticed the drop yet, so retry every few seconds for about a
minute.

```csharp
static async Task<RelayClient?> RecoverAsync(RelayOptions options, string token, CancellationToken cancel)
{
    for (var attempt = 0; attempt < 20; attempt++)
    {
        await Task.Delay(TimeSpan.FromSeconds(3), cancel);
        var result = await RelayClient.TryReconnectAsync(options, token, cancel);
        if (result.Success)
            return result.Value;
        cancel.ThrowIfCancellationRequested();
    }

    return null;
}

// In the event loop
try
{
    await foreach (var message in relay.ReadEventsAsync(cancel))
        Handle(message);
}
catch (RelayClosedException closed) when (closed.CanReconnect)
{
    var token = relay.State.ReconnectToken;
    await relay.DisposeAsync();
    var recovered = await RecoverAsync(options, token, cancel);
}
```

## Rejoin after an app restart

To survive a restart, save the token, the endpoint and the packet size, in protected storage: the token is a secret
and the only way back into the match. A token cannot be requested again.

## After reconnecting

- The others receive `PeerJoined` with reason `reconnected`.
- A returning Master does not get the role back. Check `State.IsMaster`.
- The relay keeps no game state. The current Master should send the full state to a returning player.
- You may use a different transport than before.
