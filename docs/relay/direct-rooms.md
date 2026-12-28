# Direct rooms

A Direct room is for playing with friends. Your game creates it over HTTP and shares the invite code through its
own channel. Matchmaking is not involved.

## Host

```csharp
using var http = new RelayHttpClient(new Uri("https://relay.example.com"));
var room = await http.CreateDirectRoomAsync(maxPlayers: 4, cancel);

var options = new RelayOptions(new Uri("wss://relay.example.com/ws"));
await using var relay = await RelayClient.JoinDirectMasterAsync(options, room.JoinToken, cancel);

ShowInviteCode(room.InviteCode);

await foreach (var message in relay.ReadEventsAsync(cancel))
{
    if (message is PeerJoined && relay.State.Players.Count == 2)
        await relay.StartMatchAsync(cancel);
}
```

## Guest

```csharp
await using var relay = await RelayClient.JoinDirectGuestAsync(options, inviteCode, cancel);
await foreach (var message in relay.ReadEventsAsync(cancel))
{
    if (message is MatchStarted)
        StartGame(relay);
}
```

## Rules

- The creator must join within `DirectRoom.TokenTtlSeconds`, or the room closes.
- `JoinToken` stays on the creator's device. The invite code is a secret too: do not log it.
- `maxPlayers` omitted means the server's per-room maximum (16 by default).
- Before the start the Master can [lock the room, rotate the code and kick players](master.md).
- `StartMatchAsync` ends the invite code and nobody new can join.
- A Master who does not start in time (10 minutes by default) loses the room with reason `start_timeout`.
- Check `GetProtocolsAsync().DirectRoomsEnabled` before offering the feature.
