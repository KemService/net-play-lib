using System.Buffers.Binary;
using System.Net.Security;
using System.Net.Sockets;

namespace NetPlayLib.GameRelay.Transport;

/// <summary>
/// Length-prefixed messages: length 0 is a keepalive, 2 is a close code, longer is a relay frame.
/// The <c>tcps</c> scheme adds TLS, for a relay behind a TLS proxy.
/// </summary>
internal sealed class TcpTransport : RelayTransport
{
    #region Fields

    private const int PrefixSize = 4;
    private const int CloseSize = 2;

    private readonly RelayOptions options;
    private readonly Socket socket = new(SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
    // Keepalive replies are written by the receive side, next to the connection's sends.
    private readonly SemaphoreSlim writeLock = new(1);
    private readonly byte[] prefix = new byte[PrefixSize];
    private Stream? stream;

    #endregion

    #region Constructors

    internal TcpTransport(RelayOptions options)
    {
        this.options = options;
    }

    #endregion

    #region Operations

    internal override async Task ConnectAsync(CancellationToken cancellationToken)
    {
        var host = options.Endpoint.IdnHost;
        await socket.ConnectAsync(host, options.Endpoint.Port, cancellationToken).ConfigureAwait(false);
        stream = new NetworkStream(socket, ownsSocket: false);
        if (options.Endpoint.Scheme != "tcps")
            return;

        var secure = new SslStream(stream);
        stream = secure;
        await secure.AuthenticateAsClientAsync(
            new SslClientAuthenticationOptions { TargetHost = host }, cancellationToken).ConfigureAwait(false);
    }

    internal override Task SendAsync(byte[] frame, CancellationToken cancellationToken) =>
        WriteAsync(frame, cancellationToken);

    internal override async Task<TransportMessage> ReceiveAsync(CancellationToken cancellationToken)
    {
        while (true)
        {
            // The server sends a keepalive well within this time.
            using var idle = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            idle.CancelAfter(options.KeepAliveInterval + options.KeepAliveTimeout);

            var read = await ReadAsync(prefix, idle.Token).ConfigureAwait(false);
            if (read < PrefixSize)
                return TransportMessage.Closed(null);

            var length = BinaryPrimitives.ReadUInt32BigEndian(prefix);
            if (length == 0)
            {
                await WriteAsync(ReadOnlyMemory<byte>.Empty, idle.Token).ConfigureAwait(false);
                continue;
            }

            if (length == 1 || length > options.MaxPacketSizeBytes)
                throw new InvalidDataException("Invalid relay TCP message length.");

            var body = new byte[length];
            if (await ReadAsync(body, idle.Token).ConfigureAwait(false) < body.Length)
                throw new EndOfStreamException();
            return length == CloseSize
                ? TransportMessage.Closed(BinaryPrimitives.ReadUInt16BigEndian(body))
                : TransportMessage.Data(body);
        }
    }

    internal override async Task CloseAsync(ushort code, CancellationToken cancellationToken)
    {
        var body = new byte[CloseSize];
        BinaryPrimitives.WriteUInt16BigEndian(body, code);
        await WriteAsync(body, cancellationToken).ConfigureAwait(false);
        // Closing outright could reset the connection before the server reads the code.
        socket.Shutdown(SocketShutdown.Send);
    }

    internal override void Abort() => socket.Dispose();

    public override void Dispose()
    {
        stream?.Dispose();
        socket.Dispose();
    }

    #endregion

    #region Reading

    // Some runtimes ignore the token once a socket read is pending, so canceling also drops the socket.
    private async Task<int> ReadAsync(byte[] buffer, CancellationToken cancellationToken)
    {
        using (cancellationToken.Register(socket.Dispose))
        {
            try
            {
                return await Connected.ReadFullAsync(buffer, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception) when (cancellationToken.IsCancellationRequested)
            {
                throw new OperationCanceledException(cancellationToken);
            }
        }
    }

    #endregion

    #region Writing

    private Stream Connected => stream ?? throw new InvalidOperationException("The transport is not connected.");

    private async Task WriteAsync(ReadOnlyMemory<byte> body, CancellationToken cancellationToken)
    {
        var message = new byte[PrefixSize + body.Length];
        BinaryPrimitives.WriteUInt32BigEndian(message, (uint)body.Length);
        body.CopyTo(message.AsMemory(PrefixSize));
        await writeLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await Connected.WriteAsync(message, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            writeLock.Release();
        }
    }

    #endregion
}
