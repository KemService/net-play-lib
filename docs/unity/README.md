# Unity

The package `com.kemservice.netplaylib` brings Net Play Lib to Unity, using the netstandard2.1 build of the
libraries plus Unity-specific session storage.

| | |
| --- | --- |
| Unity | 2021.3 or later |
| Api Compatibility Level | .NET Standard 2.1 |
| Platforms | Windows, macOS, Linux, Android, iOS |
| Not supported | WebGL |

## Pages

| Page | Content |
| --- | --- |
| [Installation](installation.md) | Add the package and set up the project |
| [Quickstart](quickstart.md) | A `MonoBehaviour` that signs in, finds a match and plays |
| [Async and threading](async-and-threading.md) | Main thread, cancellation, disposal |
| [Session storage](session-storage.md) | `UnitySessionStore`, guests, profiles |
| [Mobile](mobile.md) | Backgrounding, reconnect, restored devices |
| [IL2CPP and stripping](il2cpp.md) | `link.xml` |
| [Building the package](building-package.md) | Rebuild the DLLs |
| [Troubleshooting](troubleshooting.md) | Common problems |

The APIs are described in [account](../account/README.md), [matchmaking](../matchmaking/README.md) and
[relay](../relay/README.md). In Unity, one difference applies everywhere: JSON values are Newtonsoft `JToken`, not
`System.Text.Json.JsonElement`.
