# Troubleshooting

| Symptom | Cause and fix |
| --- | --- |
| Game freezes on a call | A blocking method, `.Result` or `.Wait()`. Use `await` with the `*Async` method |
| `UnityException`: can only be called from the main thread | `UnitySessionStore` created off the main thread, or `ConfigureAwait(false)` before using Unity objects |
| Compile errors on library types | Api Compatibility Level is not .NET Standard 2.1, or your `.asmdef` does not reference `KemService.NetPlayLib` |
| Multiple precompiled assemblies named `System.Threading.Channels` | Your project already ships that DLL. Keep one copy |
| Works in the editor, fails in an IL2CPP build | [Stripping](il2cpp.md): check `link.xml` and preserve your own classes |
| `JsonElement` does not fit a parameter | The Unity build takes Newtonsoft `JToken` |
| No network on Android | Set **Internet Access** to **Require** |
| Relay disconnects while loading a scene | Events are not being read. Keep the loop running and do not block the main thread |
| Old connection still active after leaving Play Mode | Cancel and dispose in `OnDestroy` |
| `INVALID_TOKEN` when joining | Join tokens are single-use and short lived. Join as soon as `MatchFound` arrives |
| Guest account gone after restoring a phone | [Expected](session-storage.md#protection-and-its-limits) without an upgrade or link |

See also [relay errors](../relay/errors.md), [matchmaking errors](../matchmaking/errors.md) and
[account errors](../account/errors.md).
