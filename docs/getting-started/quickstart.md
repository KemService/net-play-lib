# Quickstart

A console program (.NET 10) that creates a guest, finds a solo match and joins the relay.

```csharp
using System;
using System.Threading;
using NetPlayLib;
using NetPlayLib.AccountService;
using NetPlayLib.GameMatchMaking;
using NetPlayLib.GameMatchMaking.Solo;
using NetPlayLib.GameRelay;

using var stop = new CancellationTokenSource(TimeSpan.FromMinutes(5));
var cancel = stop.Token;

// 1. Sign in
var account = new AccountClient(new Uri(args[0]));
User user = await account.RegisterGuestAsync(cancellationToken: cancel);

// 2. Matchmake
await using var matchmaking = await user.ConnectMatchmakingAsync(
    new MatchmakingOptions(new Uri(args[1])), cancel);
await matchmaking.Solo.FindAsync(args[2], args[3], cancellationToken: cancel);

MatchFound? found = null;
await foreach (var message in matchmaking.ReadEventsAsync(cancel))
{
    if (message is MatchFound match)
    {
        found = match;
        break;
    }

    if (message is MatchFailed failed)
    {
        Console.WriteLine($"No match: {failed.ErrorCode}");
        return;
    }
}

if (found == null)
    return;

// 3. Play
var endpoint = new UriBuilder("wss", found.ServerHost, found.ServerPort, "/ws").Uri;
await using var relay = await RelayClient.JoinMatchAsync(new RelayOptions(endpoint), found.JoinToken, cancel);

await foreach (var message in relay.ReadEventsAsync(cancel))
    Console.WriteLine(message.GetType().Name);
```

Run it with your own values:

```powershell
dotnet run -- https://account.example.com wss://match.example.com/ws/matchmaking my-game duel
```

This creates a new guest on every run. To keep the account, add a [session store](../account/sessions.md).

The relay scheme and path depend on your deployment. A match ends with `RelayClosedException`; see
[relay quickstart](../relay/quickstart.md) for handling it.
