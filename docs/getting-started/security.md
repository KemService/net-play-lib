# Security

## Secrets the library hands you

Never log them, put them in exception messages or send them to analytics:

- passwords and verification codes
- access, refresh and guest tokens (`SessionData`)
- join tokens and reconnect tokens
- invite codes

`ToString()` of the library types that carry them returns only the type name. Reading the property and formatting it
yourself bypasses that.

## Encryption

Use `https` and `wss` (or `tcps`). `http`, `ws`, `tcp` and `kcp` are not encrypted.

## Storage

Keep tokens in protected storage: Keychain, Keystore or your platform's equivalent. See
[sessions](../account/sessions.md) and [Unity session storage](../unity/session-storage.md).

## Untrusted input

Chat, game payloads, user data, kick reasons and names come from other players. Validate lengths and formats before
using them, and escape text before showing it.

## Client only

A game client must never hold service keys or call server or admin APIs.
