using System.Collections.Concurrent;
using System.Net.WebSockets;
using Newtonsoft.Json.Linq;
using System.Threading.Channels;
using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Connection;

internal sealed partial class MatchmakingConnection : IAsyncDisposable
{
    #region Fields

    private readonly MatchmakingOptions options;
    private readonly ClientWebSocket socket = new();
    private readonly CancellationTokenSource lifetime = new();
    private readonly SemaphoreSlim sendLock = new(1);
    private readonly ConcurrentDictionary<uint, TaskCompletionSource<JToken>> requests = new();

    private readonly Channel<MatchmakingEvent> events = Channel.CreateBounded<MatchmakingEvent>(
        new BoundedChannelOptions(1024) { SingleReader = true });

    private readonly object disposeLock = new();
    private Task? disposeTask;
    private Task receiveLoop = Task.CompletedTask;
    private Task heartbeat = Task.CompletedTask;
    private long nextRequestId;
    private int stopped;
    private int unansweredPings;

    internal string UserId { get; private set; } = "";

    #endregion

    #region Constructors

    internal MatchmakingConnection(MatchmakingOptions options)
    {
        if (options is null)
            throw new ArgumentNullException(nameof(options));
        if (options.Endpoint is not { IsAbsoluteUri: true, Scheme: "ws" or "wss" })
            throw new ArgumentException("An absolute ws or wss endpoint is required.", nameof(options));
        if (options.RequestTimeout <= TimeSpan.Zero || options.RequestTimeout > TimeSpan.FromDays(1)
            || options.HeartbeatInterval <= TimeSpan.Zero || options.HeartbeatInterval > TimeSpan.FromDays(1)
            || options.MaxIncomingMessageBytes < MatchmakingFrameCodec.HeaderSize)
            throw new ArgumentOutOfRangeException(nameof(options), "Invalid matchmaking limits.");

        this.options = options;
        socket.Options.AddSubProtocol("mm.v1");
    }

    #endregion

    #region Lifecycle

    internal async Task OpenAsync(string? accessToken, CancellationToken cancellationToken)
    {
        await socket.ConnectAsync(options.Endpoint, cancellationToken).ConfigureAwait(false);
        if (socket.SubProtocol != "mm.v1")
            throw new InvalidDataException("The server did not negotiate mm.v1.");

        receiveLoop = ReceiveAsync();
        var data = await CommandAsync(MatchmakingOpcode.Authenticate, new { accessToken }, cancellationToken)
            .ConfigureAwait(false);
        UserId = (data as JObject)?["user_id"] is { Type: JTokenType.String } userId
            ? (string)userId!
            : throw new InvalidDataException("Missing authenticated user ID.");
        heartbeat = HeartbeatAsync();
    }

    private void Stop(Exception? error)
    {
        if (Interlocked.Exchange(ref stopped, 1) != 0)
            return;

        lifetime.Cancel();
        socket.Abort();
        foreach (var request in requests.Values)
            request.TrySetException(error ?? new IOException("The matchmaking connection is closed."));
        events.Writer.TryComplete(error);
    }

    public ValueTask DisposeAsync()
    {
        lock (disposeLock)
            return new ValueTask(disposeTask ??= DisposeCoreAsync());
    }

    private async Task DisposeCoreAsync()
    {
        Stop(null);
        await Task.WhenAll(receiveLoop, heartbeat).ConfigureAwait(false);
        await sendLock.WaitAsync().ConfigureAwait(false);
        try
        {
            socket.Dispose();
            lifetime.Dispose();
        }
        finally
        {
            sendLock.Release();
        }
    }

    #endregion

    #region Commands

    internal async Task<JToken> CommandAsync(MatchmakingOpcode opcode, object data,
        CancellationToken cancellationToken)
    {
        if (Volatile.Read(ref stopped) != 0)
            throw new IOException("The matchmaking connection is closed.");

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(options.RequestTimeout);
        var requestId = checked((uint)Interlocked.Increment(ref nextRequestId));
        var response = new TaskCompletionSource<JToken>(TaskCreationOptions.RunContinuationsAsynchronously);
        requests.TryAdd(requestId, response);
        try
        {
            await SendAsync(MatchmakingFrameCodec.Command(opcode, requestId, data), timeout.Token)
                .ConfigureAwait(false);
            return await response.Task.WaitAsync(timeout.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested && timeout.IsCancellationRequested)
        {
            throw new TimeoutException($"Timed out waiting for matchmaking command {opcode}.");
        }
        finally
        {
            requests.TryRemove(requestId, out _);
        }
    }

    internal async Task<IReadOnlyList<MatchmakingMode>> ListModesAsync(MatchmakingOpcode opcode, string gameCode,
        CancellationToken cancellationToken)
    {
        var data = await CommandAsync(opcode, new { gameCode }, cancellationToken).ConfigureAwait(false);
        return MatchmakingFrameCodec.Read<MatchmakingModeList>(data).Items;
    }

    private async Task SendAsync(byte[] frame, CancellationToken cancellationToken)
    {
        await sendLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (Volatile.Read(ref stopped) != 0)
                throw new IOException("The matchmaking connection is closed.");
            await socket.SendAsync(frame.AsMemory(), WebSocketMessageType.Binary, true, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (Exception error) when (error is WebSocketException or OperationCanceledException)
        {
            Stop(error);
            throw;
        }
        finally
        {
            sendLock.Release();
        }
    }

    #endregion

    #region Events

    internal IAsyncEnumerable<MatchmakingEvent> ReadEventsAsync(CancellationToken cancellationToken) =>
        events.Reader.ReadAllAsync(cancellationToken);

    #endregion
}
