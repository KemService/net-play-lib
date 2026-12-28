# Relay quickstart

Join a game that Matchmaking allocated, send input to the Master and read events.
`match` is the [`MatchFound`](../matchmaking/events.md) event.

```csharp
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using NetPlayLib.GameMatchMaking;
using NetPlayLib.GameRelay;
using NetPlayLib.GameRelay.Events;

static async Task PlayAsync(MatchFound match, CancellationToken cancel)
{
    // Scheme and path depend on how your relay is deployed.
    var endpoint = new UriBuilder("wss", match.ServerHost, match.ServerPort, "/ws").Uri;

    await using var relay = await RelayClient.JoinMatchAsync(new RelayOptions(endpoint), match.JoinToken, cancel);

    if (!relay.State.IsMaster)
        await relay.SendToMasterAsync(new byte[] { 1, 2, 3 }, cancel);

    try
    {
        await foreach (var message in relay.ReadEventsAsync(cancel))
        {
            switch (message)
            {
                case GameMessage game when relay.State.IsMaster:
                    await relay.BroadcastAsync(game.Payload, cancel);
                    break;
                case PeerJoined joined:
                    Console.WriteLine($"Peer {joined.PeerId} joined.");
                    break;
                case RoomClosed closed:
                    Console.WriteLine($"Room closed: {closed.Reason}");
                    break;
            }
        }
    }
    catch (RelayClosedException closed)
    {
        // Also thrown after RoomClosed or Kicked, with CanReconnect == false.
        Console.WriteLine($"Disconnected, can reconnect: {closed.CanReconnect}");
    }
}
```

Three rules:

- Keep **one** consumer of `ReadEventsAsync` and keep it running. A connection whose events are not read is closed.
- Check `relay.State.IsMaster` before a Master-only call. It can change during the game.
- Treat every payload and chat text as untrusted input.

Next: [messaging](messaging.md), [reconnect](reconnect.md), [errors](errors.md).
