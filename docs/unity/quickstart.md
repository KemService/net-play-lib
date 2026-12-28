# Quickstart

Add this component to a GameObject and fill in the four fields in the Inspector. It continues the saved account or
creates a guest, finds a solo match, then joins the relay.

The servers must be set up as described in the [.NET quickstart](../getting-started/quickstart.md).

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

## What happens

1. `ContinueSessionAsync` restores the saved account, or returns `null`.
2. Without one, the saved guest signs in again; otherwise a new guest is registered. See [session storage](session-storage.md).
3. `ConnectMatchmakingAsync` opens matchmaking; `Solo.FindAsync` queues.
4. The first `MatchFound` event carries the relay address and join token.
5. `JoinMatchAsync` takes the seat and `ReadEventsAsync` receives the game.

The example joins with `wss` and the path `/ws`; use what your relay deployment provides.

The loop only logs events. For sending and Master duties see [messaging](../relay/messaging.md) and
[Master actions](../relay/master.md).
