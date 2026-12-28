# Messaging

## Game bytes

The payload is your own format. The relay copies it unchanged and tells the receiver the sender's `PeerId`.

| Method | Who may call | Who receives | Arrives as `GameMessageKind` |
| --- | --- | --- | --- |
| `SendToMasterAsync(payload)` | Anyone but the Master | Master | `ToMaster` |
| `SendToPeerAsync(peerId, payload)` | Master | One player | `ToPeer` |
| `BroadcastAsync(payload)` | Master | Every other player | `Broadcast` |
| `MulticastAsync(peerIds, payload)` | Master | 1 to 255 chosen players | `Multicast` |
| `SendPrivateAsync(peerId, payload)` | Anyone | One other player | `Private` |

```csharp
await relay.SendToMasterAsync(new byte[] { 1, 42 }, cancel);

await foreach (var message in relay.ReadEventsAsync(cancel))
{
    if (message is GameMessage game)
        Apply(game.SenderPeerId, game.Kind, game.Payload.Span);
}
```

- `peerId` must not be 0.
- A frame is the payload plus a 3-byte header (a multicast also carries its target list). Larger than
  `MaxPacketSizeBytes` throws `ArgumentException`.
- **Sending is fire and forget.** The task completes when the frame is sent. A server refusal, for example
  `NOT_MASTER`, arrives later as a [`RelayProtocolError`](events.md) event.
- Messages to a missing Master are queued on the server (128 per room by default).

## Rate limit

A connection may send 120 frames per second (burst 240, both defaults), pings included. Excess frames are dropped,
only the first drop is reported, and after 50 drops the server disconnects. Put several changes into one frame.

A receiver that reads too slowly is disconnected, so do not block the event loop.

## Chat

```csharp
await relay.SendChatAsync("good luck", cancel);
await relay.SendPrivateChatAsync(peerId, "hi", cancel);
```

Chat is a command: it waits for the server's answer and throws `RelayException` on refusal. A message may be up to
2048 UTF-8 bytes. It arrives as `ChatMessage` with `Scope` `room` or `private`. Use it for chat, not gameplay.

## Ping

```csharp
TimeSpan roundTrip = await relay.PingAsync(cancel);
```

Keep reading events while a ping is pending. One ping every few seconds is enough.
