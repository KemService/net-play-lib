using System.Buffers.Binary;

namespace NetPlayLib.GameRelay.Transport;

/// <summary>
/// The KCP protocol in message mode, after ikcp.c by skywind3000 (MIT license), with the relay's settings:
/// MTU 1400, windows 128, nodelay, 10 ms interval, fast resend 2, no congestion control.
/// Not thread-safe.
/// </summary>
internal sealed class Kcp
{
    #region Fields

    private const int HeaderSize = 24;
    private const int Mtu = 1400;
    private const int Mss = Mtu - HeaderSize;
    private const int Window = 128;

    private const byte CommandPush = 81;
    private const byte CommandAck = 82;
    private const byte CommandAskWindow = 83;
    private const byte CommandTellWindow = 84;

    private const int Interval = 10;
    private const int MinRto = 30;
    private const int DefaultRto = 200;
    private const int MaxRto = 60000;
    private const int FastResend = 2;
    private const int FastResendLimit = 5;
    private const int DeadLink = 20;
    private const uint ProbeInitial = 7000;
    private const uint ProbeLimit = 120000;

    /// <summary>The largest message: all its fragments must fit the receive window.</summary>
    internal const int MaxMessageSize = (Window - 1) * Mss;

    private readonly uint conversation;
    private readonly Action<ReadOnlyMemory<byte>> output;
    private readonly byte[] datagram = new byte[Mtu];
    private int datagramLength;

    private readonly Queue<Segment> sendQueue = new();
    private readonly LinkedList<Segment> sendBuffer = new();
    private readonly SortedDictionary<uint, Segment> receiveBuffer = new();
    private readonly Queue<Segment> receiveQueue = new();
    private readonly List<(uint Number, uint Timestamp)> acks = new();

    private uint sendUnacknowledged;
    private uint sendNext;
    private uint receiveNext;
    private int remoteWindow = Window;
    private int smoothedRtt;
    private int rttVariance;
    private int rto = DefaultRto;
    private uint probeWait;
    private uint probeAt;
    private bool askWindow;
    private bool tellWindow;

    /// <summary>Set when a segment has been sent too many times without an acknowledgement.</summary>
    internal bool IsDead { get; private set; }

    /// <summary>Segments not yet acknowledged.</summary>
    internal int Pending => sendBuffer.Count + sendQueue.Count;

    #endregion

    #region Constructors

    internal Kcp(uint conversation, Action<ReadOnlyMemory<byte>> output)
    {
        this.conversation = conversation;
        this.output = output;
    }

    #endregion

    #region Messages

    internal void Send(ReadOnlySpan<byte> message)
    {
        if (message.IsEmpty || message.Length > MaxMessageSize)
            throw new ArgumentException("Invalid KCP message size.", nameof(message));

        var count = (message.Length + Mss - 1) / Mss;
        for (var i = 0; i < count; i++)
        {
            var length = Math.Min(Mss, message.Length);
            sendQueue.Enqueue(new Segment((byte)(count - i - 1), message[..length].ToArray()));
            message = message[length..];
        }
    }

    /// <summary>The next whole message, or <c>null</c> when none is complete.</summary>
    internal byte[]? Receive()
    {
        if (!receiveQueue.TryPeek(out var first) || receiveQueue.Count < first.Fragment + 1)
            return null;

        var size = 0;
        foreach (var segment in receiveQueue)
        {
            size += segment.Data.Length;
            if (segment.Fragment == 0)
                break;
        }

        var wasFull = receiveQueue.Count >= Window;
        var message = new byte[size];
        var offset = 0;
        Segment part;
        do
        {
            part = receiveQueue.Dequeue();
            part.Data.CopyTo(message.AsSpan(offset));
            offset += part.Data.Length;
        }
        while (part.Fragment != 0);

        MoveReceived();
        tellWindow |= wasFull && receiveQueue.Count < Window;
        return message;
    }

    private void MoveReceived()
    {
        while (receiveQueue.Count < Window && receiveBuffer.Remove(receiveNext, out var segment))
        {
            receiveQueue.Enqueue(segment);
            receiveNext++;
        }
    }

    #endregion

    #region Input

    /// <summary>Takes one datagram from the server. Anything malformed is ignored, like a lost datagram.</summary>
    internal void Input(ReadOnlySpan<byte> data, uint now)
    {
        uint? highestAck = null;
        while (data.Length >= HeaderSize)
        {
            if (BinaryPrimitives.ReadUInt32LittleEndian(data) != conversation)
                return;

            var command = data[4];
            var fragment = data[5];
            var window = BinaryPrimitives.ReadUInt16LittleEndian(data[6..]);
            var timestamp = BinaryPrimitives.ReadUInt32LittleEndian(data[8..]);
            var number = BinaryPrimitives.ReadUInt32LittleEndian(data[12..]);
            var unacknowledged = BinaryPrimitives.ReadUInt32LittleEndian(data[16..]);
            var length = BinaryPrimitives.ReadUInt32LittleEndian(data[20..]);
            data = data[HeaderSize..];
            if (length > data.Length || command is < CommandPush or > CommandTellWindow)
                return;

            remoteWindow = window;
            Acknowledge(unacknowledged);

            switch (command)
            {
                case CommandAck:
                    UpdateRtt(Difference(now, timestamp));
                    Remove(number);
                    if (highestAck is not { } highest || Difference(number, highest) > 0)
                        highestAck = number;
                    break;
                case CommandPush when Difference(number, receiveNext + Window) < 0:
                    acks.Add((number, timestamp));
                    if (Difference(number, receiveNext) >= 0)
                    {
                        receiveBuffer.TryAdd(number, new Segment(fragment, data[..(int)length].ToArray()));
                        MoveReceived();
                    }

                    break;
                case CommandAskWindow:
                    tellWindow = true;
                    break;
            }

            data = data[(int)length..];
        }

        if (highestAck is { } acked)
        {
            foreach (var segment in sendBuffer)
            {
                if (Difference(segment.Number, acked) < 0)
                    segment.SkippedAcks++;
            }
        }
    }

    // Everything before this number has arrived.
    private void Acknowledge(uint unacknowledged)
    {
        while (sendBuffer.First is { } node && Difference(node.Value.Number, unacknowledged) < 0)
            sendBuffer.RemoveFirst();
        UpdateUnacknowledged();
    }

    private void Remove(uint number)
    {
        for (var node = sendBuffer.First; node is not null; node = node.Next)
        {
            if (node.Value.Number == number)
            {
                sendBuffer.Remove(node);
                break;
            }
        }

        UpdateUnacknowledged();
    }

    private void UpdateUnacknowledged() =>
        sendUnacknowledged = sendBuffer.First?.Value.Number ?? sendNext;

    private void UpdateRtt(int rtt)
    {
        if (rtt < 0)
            return;

        if (smoothedRtt == 0)
        {
            smoothedRtt = rtt;
            rttVariance = rtt / 2;
        }
        else
        {
            rttVariance = (3 * rttVariance + Math.Abs(rtt - smoothedRtt)) / 4;
            smoothedRtt = Math.Max(1, (7 * smoothedRtt + rtt) / 8);
        }

        rto = Math.Clamp(smoothedRtt + Math.Max(Interval, 4 * rttVariance), MinRto, MaxRto);
    }

    #endregion

    #region Output

    /// <summary>Sends acknowledgements, new data and retransmissions.</summary>
    internal void Flush(uint now)
    {
        var window = (ushort)Math.Max(0, Window - receiveQueue.Count);
        foreach (var (number, timestamp) in acks)
            Write(CommandAck, 0, window, timestamp, number, []);
        acks.Clear();

        ProbeWindow(now);
        if (askWindow)
            Write(CommandAskWindow, 0, window, 0, 0, []);
        if (tellWindow)
            Write(CommandTellWindow, 0, window, 0, 0, []);
        askWindow = tellWindow = false;

        var sendWindow = Math.Min(Window, remoteWindow);
        while (Difference(sendNext, sendUnacknowledged + (uint)sendWindow) < 0 && sendQueue.TryDequeue(out var queued))
        {
            queued.Number = sendNext++;
            sendBuffer.AddLast(queued);
        }

        foreach (var segment in sendBuffer)
        {
            if (segment.Transmissions == 0)
                segment.Rto = rto;
            else if (Difference(now, segment.ResendAt) >= 0)
                segment.Rto = Math.Min(MaxRto, segment.Rto + segment.Rto / 2);
            else if (segment.SkippedAcks < FastResend || segment.Transmissions > FastResendLimit)
                continue;

            segment.Transmissions++;
            segment.SkippedAcks = 0;
            segment.ResendAt = now + (uint)segment.Rto;
            Write(CommandPush, segment.Fragment, window, now, segment.Number, segment.Data);
            IsDead |= segment.Transmissions >= DeadLink;
        }

        Emit();
    }

    // Asks for the window again when the server reported it as full.
    private void ProbeWindow(uint now)
    {
        if (remoteWindow != 0)
        {
            probeWait = 0;
            return;
        }

        if (probeWait == 0)
        {
            probeWait = ProbeInitial;
        }
        else if (Difference(now, probeAt) >= 0)
        {
            probeWait = Math.Min(ProbeLimit, probeWait + probeWait / 2);
            askWindow = true;
        }
        else
        {
            return;
        }

        probeAt = now + probeWait;
    }

    private void Write(byte command, byte fragment, ushort window, uint timestamp, uint number,
        ReadOnlySpan<byte> data)
    {
        if (datagramLength + HeaderSize + data.Length > Mtu)
            Emit();

        var header = datagram.AsSpan(datagramLength);
        BinaryPrimitives.WriteUInt32LittleEndian(header, conversation);
        header[4] = command;
        header[5] = fragment;
        BinaryPrimitives.WriteUInt16LittleEndian(header[6..], window);
        BinaryPrimitives.WriteUInt32LittleEndian(header[8..], timestamp);
        BinaryPrimitives.WriteUInt32LittleEndian(header[12..], number);
        BinaryPrimitives.WriteUInt32LittleEndian(header[16..], receiveNext);
        BinaryPrimitives.WriteUInt32LittleEndian(header[20..], (uint)data.Length);
        data.CopyTo(header[HeaderSize..]);
        datagramLength += HeaderSize + data.Length;
    }

    private void Emit()
    {
        if (datagramLength == 0)
            return;

        output(datagram.AsMemory(0, datagramLength));
        datagramLength = 0;
    }

    // Numbers and timestamps wrap around.
    private static int Difference(uint later, uint earlier) => unchecked((int)(later - earlier));

    #endregion

    #region Nested types

    private sealed class Segment
    {
        #region Fields

        public byte Fragment { get; }
        public byte[] Data { get; }
        public uint Number { get; set; }
        public uint ResendAt { get; set; }
        public int Rto { get; set; }
        public int SkippedAcks { get; set; }
        public int Transmissions { get; set; }

        #endregion

        #region Constructors

        public Segment(byte fragment, byte[] data)
        {
            Fragment = fragment;
            Data = data;
        }

        #endregion
    }

    #endregion
}
