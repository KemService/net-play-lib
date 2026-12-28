# Net Play Lib for Unity

Client for Account Service, Game Matchmaking Server and Game Relay Server.

**Beta:** the public API may change between beta versions. Do not use it in production yet.

## Requirements

- Unity 2021.3 or later, **Api Compatibility Level: .NET Standard 2.1**.
- Windows, macOS, Linux, Android, iOS. **WebGL is not supported.**
- Android: set **Player Settings → Internet Access** to **Require**.

## Install

Package Manager → **+** → **Add package from git URL**:

```
https://github.com/KemService/net-play-lib.git?path=src/Unity/com.kemservice.netplaylib#v1.0.0-beta
```

`#v1.0.0-beta` pins the version. Without it Unity installs the latest commit of `main`.

or **Add package from disk** and pick this folder's `package.json`. Unity installs Newtonsoft.Json with it.

## Rules in Unity

- Call only the `*Async` methods. The others block the calling thread and freeze the game.
- `await` from the main thread and do not add `ConfigureAwait(false)`: the code after `await`, including an
  `await foreach` over events, then runs on the main thread and may use Unity objects.
- Cancel and dispose connections in `OnDestroy`. Leaving Play Mode does not stop them by itself.
- Mobile apps in the background often lose the connection. When a relay read ends with
  `RelayClosedException.CanReconnect`, call `RelayClient.ReconnectAsync` with the `State.ReconnectToken`.
- Use `https` and `wss`. `tcp` and `kcp` are not encrypted.
- Do not log tokens or invite codes.

## Staying signed in

`UnitySessionStore` saves the session in `Application.persistentDataPath`. Create it on the main thread.

It encrypts the file with a key derived from the device identifier. This only stops a copied file from working
elsewhere. After a backup is restored on another device the file cannot be read, so **a guest account that was never
upgraded or linked is lost**. Implement `ISessionStore` with Keychain or Keystore if you need more.

After the user upgrades or links a guest, call `ForgetGuest()`.

## Example

URLs and the game code come from your game.

```csharp
using System;
using System.Threading;
using NetPlayLib;
using NetPlayLib.AccountService;
using NetPlayLib.AccountService.Session;
using NetPlayLib.GameMatchMaking;
using NetPlayLib.GameRelay;
using NetPlayLib.UnitySupport;
using UnityEngine;

public sealed class OnlineExample : MonoBehaviour
{
    #region Fields

    [SerializeField] private string accountUrl = "";
    [SerializeField] private string matchmakingUrl = "";
    [SerializeField] private string gameCode = "";
    [SerializeField] private string mode = "";

    private CancellationTokenSource lifetime;

    #endregion

    #region Unity messages

    private async void Start()
    {
        lifetime = new CancellationTokenSource();
        var cancel = lifetime.Token;
        try
        {
            var store = new UnitySessionStore();
            var user = await AccountClient.ContinueSessionAsync(store, cancellationToken: cancel);
            if (user == null)
            {
                var account = new AccountClient(new Uri(accountUrl), store);
                var guest = await SavedSession.LoadAsync(store.Guest, cancel);
                user = guest != null
                    ? await account.LoginGuestAsync(guest, cancel)
                    : await account.RegisterGuestAsync(cancellationToken: cancel);
            }

            await using var matchmaking = await user.ConnectMatchmakingAsync(
                new MatchmakingOptions(new Uri(matchmakingUrl)), cancel);
            await matchmaking.Solo.FindAsync(gameCode, mode, cancellationToken: cancel);

            await foreach (var message in matchmaking.ReadEventsAsync(cancel))
            {
                if (message is MatchFound match)
                {
                    await PlayAsync(match, cancel);
                    break;
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception error)
        {
            Debug.LogException(error);
        }
    }

    private void OnDestroy()
    {
        lifetime.Cancel();
        lifetime.Dispose();
    }

    #endregion

    #region Relay

    private async System.Threading.Tasks.Task PlayAsync(MatchFound match, CancellationToken cancel)
    {
        var endpoint = new UriBuilder("wss", match.ServerHost, match.ServerPort, "/ws").Uri;
        await using var relay = await RelayClient.JoinMatchAsync(new RelayOptions(endpoint), match.JoinToken, cancel);

        await foreach (var message in relay.ReadEventsAsync(cancel))
            Debug.Log(message.GetType().Name);
    }

    #endregion
}
```

## Updating the libraries

From the repository root, then commit the DLLs:

```powershell
.\src\Unity\build.ps1
```
