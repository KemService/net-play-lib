using System.Collections.Concurrent;
using System.Diagnostics;
using Newtonsoft.Json.Linq;
using System.Threading.Channels;
using NetPlayLib.GameRelay.Events;
using NetPlayLib.GameRelay.Protocol;
using NetPlayLib.GameRelay.Room;
using NetPlayLib.GameRelay.Transport;

namespace NetPlayLib.GameRelay.Connection;

internal sealed partial class RelayConnection : IAsyncDisposable
{
    #region Fields

    private readonly RelayOptions options;
    private readonly RelayTransport transport;
    private readonly CancellationTokenSource lifetime = new();
    private readonly SemaphoreSlim sendLock = new(1);
    private readonly ConcurrentDictionary<uint, TaskCompletionSource<JToken?>> requests = new();
    private readonly ConcurrentDictionary<ulong, TaskCompletionSource<bool>> pings = new();
    private readonly Channel<RelayEvent> events;
    private readonly object disposeLock = new();
    private Task? disposeTask;
    private Task receiveLoop = Task.CompletedTask;
    private RoomState? state;
    private long nextRequestId;
    private long nextPingNonce;
    private long received;
    private int stopped;
    private volatile bool closing;

    internal RoomState State => Volatile.Read(ref state)
        ?? throw new InvalidOperationException("The room has not been joined.");

    #endregion

    #region Constructors

    internal RelayConnection(RelayOptions options)
    {
        if (options is null)
            throw new ArgumentNullException(nameof(options));
        if (!IsValid(options.RequestTimeout) || !IsValid(options.KeepAliveInterval)
            || !IsValid(options.KeepAliveTimeout) || options.MaxPacketSizeBytes < RelayFrameCodec.HeaderSize
            || options.EventCapacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(options), "Invalid relay limits.");

        this.options = options;
        events = Channel.CreateBounded<RelayEvent>(
            new BoundedChannelOptions(options.EventCapacity) { SingleReader = true });
        transport = RelayTransport.Create(options);

        static bool IsValid(TimeSpan value) => value > TimeSpan.Zero && value <= TimeSpan.FromDays(1);
    }

    #endregion

    #region Lifecycle

    internal async Task OpenAsync(RelayOpcode opcode, object credentials, CancellationToken cancellationToken)
    {
        using (var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
        {
            timeout.CancelAfter(options.RequestTimeout);
            try
            {
                await transport.ConnectAsync(timeout.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                throw new TimeoutException("Timed out connecting to the relay.");
            }
        }

        receiveLoop = ReceiveAsync();
        await CommandAsync(opcode, credentials, cancellationToken).ConfigureAwait(false);
        if (transport.NeedsPingKeepAlive)
            _ = KeepAliveAsync(lifetime.Token);
    }

    /// <summary>
    /// Closes with the given code. In the lobby 1000 frees the seat; during a match, and with any other code,
    /// the seat is kept.
    /// </summary>
    internal async Task CloseAsync(ushort code, CancellationToken cancellationToken)
    {
        if (Volatile.Read(ref stopped) != 0)
            return;

        closing = true;
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(options.RequestTimeout);
        try
        {
            await sendLock.WaitAsync(timeout.Token).ConfigureAwait(false);
            try
            {
                await transport.CloseAsync(code, timeout.Token).ConfigureAwait(false);
            }
            finally
            {
                sendLock.Release();
            }

            if (transport.WaitsForPeerClose)
                await receiveLoop.WaitAsync(timeout.Token).ConfigureAwait(false);
        }
        catch (Exception error) when (IsConnectionFailure(error) || error is InvalidOperationException)
        {
            // The socket is dropped below either way.
            cancellationToken.ThrowIfCancellationRequested();
        }
        finally
        {
            Stop(null);
        }
    }

    private void Stop(Exception? error)
    {
        if (Interlocked.Exchange(ref stopped, 1) != 0)
            return;

        lifetime.Cancel();
        transport.Abort();
        var failure = error ?? new IOException("The relay connection is closed.");
        foreach (var request in requests.Values)
            request.TrySetException(failure);
        foreach (var ping in pings.Values)
            ping.TrySetException(failure);
        events.Writer.TryComplete(error);
    }

    public ValueTask DisposeAsync()
    {
        lock (disposeLock)
            return new ValueTask(disposeTask ??= DisposeCoreAsync());
    }

    private async Task DisposeCoreAsync()
    {
        await CloseAsync(RelayCloseCode.GoingAway, CancellationToken.None).ConfigureAwait(false);
        await receiveLoop.ConfigureAwait(false);
        await sendLock.WaitAsync().ConfigureAwait(false);
        try
        {
            transport.Dispose();
            lifetime.Dispose();
        }
        finally
        {
            sendLock.Release();
        }
    }

    #endregion

    #region Commands

    internal async Task<JToken?> CommandAsync(RelayOpcode opcode, object data,
        CancellationToken cancellationToken)
    {
        ThrowIfStopped();
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(options.RequestTimeout);
        var requestId = checked((uint)Interlocked.Increment(ref nextRequestId));
        var response = new TaskCompletionSource<JToken?>(TaskCreationOptions.RunContinuationsAsynchronously);
        requests.TryAdd(requestId, response);
        try
        {
            await SendAsync(RelayFrameCodec.Command(opcode, requestId, data), timeout.Token).ConfigureAwait(false);
            return await response.Task.WaitAsync(timeout.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested && timeout.IsCancellationRequested)
        {
            throw new TimeoutException($"Timed out waiting for relay command {opcode}.");
        }
        finally
        {
            requests.TryRemove(requestId, out _);
        }
    }

    internal Task<TimeSpan> PingAsync(CancellationToken cancellationToken) =>
        PingAsync(options.RequestTimeout, cancellationToken);

    private async Task<TimeSpan> PingAsync(TimeSpan wait, CancellationToken cancellationToken)
    {
        ThrowIfStopped();
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(wait);
        var nonce = (ulong)Interlocked.Increment(ref nextPingNonce);
        var pong = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        pings.TryAdd(nonce, pong);
        try
        {
            var payload = new byte[sizeof(ulong)];
            System.Buffers.Binary.BinaryPrimitives.WriteUInt64BigEndian(payload, nonce);
            var started = Stopwatch.GetTimestamp();
            await SendAsync(RelayFrameCodec.Frame(RelayOpcode.Ping, 0, payload), timeout.Token).ConfigureAwait(false);
            await pong.Task.WaitAsync(timeout.Token).ConfigureAwait(false);
            return Polyfills.ElapsedSince(started);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested && timeout.IsCancellationRequested)
        {
            throw new TimeoutException("Timed out waiting for the relay pong.");
        }
        finally
        {
            pings.TryRemove(nonce, out _);
        }
    }

    #endregion

    #region Keepalive

    // Admitted connections only: the server rejects PING before that.
    private async Task KeepAliveAsync(CancellationToken stopping)
    {
        try
        {
            while (true)
            {
                await Task.Delay(options.KeepAliveInterval, stopping).ConfigureAwait(false);
                var before = Interlocked.Read(ref received);
                try
                {
                    await PingAsync(options.KeepAliveTimeout, stopping).ConfigureAwait(false);
                }
                catch (TimeoutException error)
                {
                    // A rate-limited ping has no pong, so any other message also proves the server is there.
                    if (Interlocked.Read(ref received) != before)
                        continue;

                    Stop(Lost(error));
                    return;
                }
            }
        }
        catch (Exception)
        {
            // The connection stopped or is closing, and that is reported elsewhere.
        }
    }

    #endregion

    #region Sending

    internal async Task SendAsync(byte[] frame, CancellationToken cancellationToken)
    {
        if (frame.Length > options.MaxPacketSizeBytes)
            throw new ArgumentException("The relay frame exceeds the packet size limit.");

        await sendLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            ThrowIfStopped();
            // Canceling a send breaks the connection, so the caller's token only covers the wait above.
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(lifetime.Token);
            timeout.CancelAfter(options.RequestTimeout);
            await transport.SendAsync(frame, timeout.Token).ConfigureAwait(false);
        }
        catch (Exception error) when (IsConnectionFailure(error))
        {
            var closed = Lost(error);
            // A send can fail because the server closed; give the receive loop time to report its close code.
            await Task.WhenAny(receiveLoop, Task.Delay(CloseReportWait)).ConfigureAwait(false);
            Stop(closed);
            throw closed;
        }
        finally
        {
            sendLock.Release();
        }
    }

    private void ThrowIfStopped()
    {
        if (Volatile.Read(ref stopped) != 0 || closing)
            throw new IOException("The relay connection is closed.");
    }

    private static bool IsConnectionFailure(Exception error) =>
        error is System.Net.WebSockets.WebSocketException or System.Net.Sockets.SocketException or IOException
            or OperationCanceledException or ObjectDisposedException;

    #endregion

    #region Events

    internal IAsyncEnumerable<RelayEvent> ReadEventsAsync(CancellationToken cancellationToken) =>
        events.Reader.ReadAllAsync(cancellationToken);

    #endregion
}
