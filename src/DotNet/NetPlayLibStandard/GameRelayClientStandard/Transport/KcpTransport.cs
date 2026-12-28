using System.Buffers.Binary;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Threading.Channels;

namespace NetPlayLib.GameRelay.Transport;

/// <summary>
/// KCP over UDP: a 1-byte message is a keepalive, 2 bytes are a close code, longer is a relay frame.
/// Traffic is not encrypted.
/// </summary>
internal sealed class KcpTransport : RelayTransport
{
    #region Fields

    private const int CloseSize = 2;
    private const int NormalCloseCode = 1000;
    // Sending waits while this many segments are unacknowledged, as a blocking socket would.
    private const int MaxPendingSegments = 256;
    private static readonly TimeSpan Tick = TimeSpan.FromMilliseconds(10);
    private static readonly TimeSpan ReservedCloseWait = TimeSpan.FromSeconds(2);

    private readonly RelayOptions options;
    private readonly object gate = new();
    private readonly CancellationTokenSource lifetime = new();
    private readonly CancellationToken stopping;
    private readonly long started = Stopwatch.GetTimestamp();
    private readonly Channel<byte[]> messages = Channel.CreateUnbounded<byte[]>();
    private readonly Kcp kcp;
    private Socket? socket;

    // The connection decides when the close is delivered, not the server.
    internal override bool WaitsForPeerClose => false;

    #endregion

    #region Constructors

    internal KcpTransport(RelayOptions options)
    {
        this.options = options;
        stopping = lifetime.Token;
        using var random = RandomNumberGenerator.Create();
        var bytes = new byte[sizeof(uint)];
        uint conversation;
        do
        {
            random.GetBytes(bytes);
            conversation = BinaryPrimitives.ReadUInt32LittleEndian(bytes);
        }
        while (conversation == 0);

        kcp = new Kcp(conversation, SendDatagram);
    }

    #endregion

    #region Operations

    internal override async Task ConnectAsync(CancellationToken cancellationToken)
    {
        var addresses = await Dns.GetHostAddressesAsync(options.Endpoint.IdnHost).WaitAsync(cancellationToken)
            .ConfigureAwait(false);
        // UDP cannot tell which address answers, so IPv4 is preferred.
        var address = addresses.OrderBy(item => item.AddressFamily != AddressFamily.InterNetwork).First();
        socket = new Socket(address.AddressFamily, SocketType.Dgram, ProtocolType.Udp);
        await socket.ConnectAsync(address, options.Endpoint.Port, cancellationToken).ConfigureAwait(false);
        _ = PumpAsync(ReadDatagramsAsync());
        _ = PumpAsync(UpdateAsync());
    }

    internal override async Task SendAsync(byte[] frame, CancellationToken cancellationToken)
    {
        if (frame.Length > Kcp.MaxMessageSize)
            throw new ArgumentException("The relay frame is too large for KCP.", nameof(frame));

        await WaitAsync(() => kcp.Pending < MaxPendingSegments, cancellationToken).ConfigureAwait(false);
        lock (gate)
            Queue(frame);
    }

    internal override async Task<TransportMessage> ReceiveAsync(CancellationToken cancellationToken)
    {
        while (true)
        {
            using var idle = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            idle.CancelAfter(options.KeepAliveInterval + options.KeepAliveTimeout);
            var message = await messages.Reader.ReadAsync(idle.Token).ConfigureAwait(false);

            if (message.Length == 1)
            {
                lock (gate)
                    Queue([0]);
                continue;
            }

            if (message.Length > options.MaxPacketSizeBytes)
                throw new InvalidDataException("Invalid relay KCP message length.");

            return message.Length == CloseSize
                ? TransportMessage.Closed(BinaryPrimitives.ReadUInt16BigEndian(message))
                : TransportMessage.Data(message);
        }
    }

    internal override async Task CloseAsync(ushort code, CancellationToken cancellationToken)
    {
        if (socket is null)
            return;

        var body = new byte[CloseSize];
        BinaryPrimitives.WriteUInt16BigEndian(body, code);
        lock (gate)
            Queue(body);

        // A kept seat is also freed up by the idle timeout, so there is less reason to wait for it.
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        if (code != NormalCloseCode)
            timeout.CancelAfter(ReservedCloseWait);
        await WaitAsync(() => kcp.Pending == 0, timeout.Token).ConfigureAwait(false);
    }

    internal override void Abort()
    {
        lock (gate)
        {
            if (lifetime.IsCancellationRequested)
                return;
            lifetime.Cancel();
            socket?.Dispose();
        }

        messages.Writer.TryComplete(new IOException("The KCP session is closed."));
    }

    public override void Dispose()
    {
        Abort();
        lifetime.Dispose();
    }

    #endregion

    #region Session

    private uint Now => unchecked((uint)(long)Polyfills.ElapsedSince(started).TotalMilliseconds);

    // Call while holding the gate.
    private void Queue(byte[] message)
    {
        if (stopping.IsCancellationRequested)
            throw new IOException("The KCP session is closed.");
        kcp.Send(message);
        kcp.Flush(Now);
    }

    private void SendDatagram(ReadOnlyMemory<byte> datagram)
    {
        try
        {
            socket?.Send(datagram.Span);
        }
        catch (SocketException)
        {
            // Ordinary packet loss: KCP retransmits.
        }
    }

    private async Task WaitAsync(Func<bool> condition, CancellationToken cancellationToken)
    {
        while (true)
        {
            lock (gate)
            {
                if (stopping.IsCancellationRequested)
                    throw new IOException("The KCP session is closed.");
                if (condition())
                    return;
            }

            await Task.Delay(Tick, cancellationToken).ConfigureAwait(false);
        }
    }

    // Ends the session when one of its loops fails.
    private async Task PumpAsync(Task loop)
    {
        try
        {
            await loop.ConfigureAwait(false);
        }
        catch (Exception error)
        {
            messages.Writer.TryComplete(error is OperationCanceledException or ObjectDisposedException
                ? new IOException("The KCP session is closed.")
                : error);
        }
    }

    private async Task ReadDatagramsAsync()
    {
        var buffer = new byte[65535];
        while (true)
        {
            int length;
            try
            {
                length = await socket!.ReceiveAsync(buffer, SocketFlags.None, stopping).ConfigureAwait(false);
            }
            catch (SocketException error) when (error.SocketErrorCode == SocketError.ConnectionReset)
            {
                // An ICMP error for one datagram; the idle timeout decides whether the session is lost.
                await Task.Delay(Tick, stopping).ConfigureAwait(false);
                continue;
            }

            lock (gate)
            {
                stopping.ThrowIfCancellationRequested();
                kcp.Input(buffer.AsSpan(0, length), Now);
                while (kcp.Receive() is { } message)
                    messages.Writer.TryWrite(message);
                kcp.Flush(Now);
            }
        }
    }

    private async Task UpdateAsync()
    {
        while (true)
        {
            await Task.Delay(Tick, stopping).ConfigureAwait(false);
            lock (gate)
            {
                stopping.ThrowIfCancellationRequested();
                kcp.Flush(Now);
                if (kcp.IsDead)
                    throw new IOException("The relay stopped acknowledging KCP data.");
            }
        }
    }

    #endregion
}
