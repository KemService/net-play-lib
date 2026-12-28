# Async and threading

## Call only the `*Async` methods

Each operation also has a blocking form. It blocks the calling thread, so on the main thread it freezes the game.

## Stay on the main thread

Call and `await` from the main thread and do not add `ConfigureAwait(false)`. The code after `await`, including the
body of an `await foreach`, then runs on the main thread and may use Unity objects.

Do not block the main thread while waiting (`.Result`, `.Wait()`): the continuation needs that thread.

## Cancel and dispose in OnDestroy

Leaving Play Mode or destroying an object does not stop connections by itself.

```csharp
public sealed class Match : MonoBehaviour
{
    private readonly CancellationTokenSource lifetime = new CancellationTokenSource();

    private async void Start()
    {
        try
        {
            await RunAsync(lifetime.Token);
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
}
```

`RunAsync` should own its clients with `await using`, so canceling also closes them. Catch exceptions inside
`async void` methods.

## One event loop per connection

Each matchmaking connection and each relay client has one consumer of `ReadEventsAsync`. Keep it running and keep
its body short: a relay connection whose events pile up (`EventCapacity`, 1024) is closed.

A paused or stalled main thread also stops event reading. Do long loading work without blocking the thread.

`IAsyncEnumerable` is used directly with `await foreach`; no coroutine wrapper is needed.
