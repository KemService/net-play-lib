using System.Buffers.Binary;
using NetPlayLib.Utils;

namespace NetPlayLib.GameRelay.Protocol;

internal static class RelayFrameCodec
{
    #region Fields

    internal const int HeaderSize = 3;
    internal const int MaxMulticastTargets = byte.MaxValue;

    #endregion

    #region Encoding

    internal static byte[] Command(RelayOpcode opcode, uint requestId, object data) =>
        Frame(opcode, 0, StrictJson.Serialize(new { requestId, data }));

    internal static byte[] Frame(RelayOpcode opcode, ushort peerId, ReadOnlySpan<byte> payload)
    {
        var frame = new byte[HeaderSize + payload.Length];
        frame[0] = (byte)opcode;
        BinaryPrimitives.WriteUInt16BigEndian(frame.AsSpan(1), peerId);
        payload.CopyTo(frame.AsSpan(HeaderSize));
        return frame;
    }

    internal static byte[] Multicast(IReadOnlyCollection<ushort> peerIds, ReadOnlySpan<byte> payload)
    {
        if (peerIds is null)
            throw new ArgumentNullException(nameof(peerIds));
        if (peerIds.Count is 0 or > MaxMulticastTargets || peerIds.Contains((ushort)0))
            throw new ArgumentException("Between 1 and 255 non-zero peer IDs are required.", nameof(peerIds));

        var targetSize = 1 + peerIds.Count * sizeof(ushort);
        var frame = new byte[HeaderSize + targetSize + payload.Length];
        frame[0] = (byte)RelayOpcode.RelayMulticast;
        frame[HeaderSize] = (byte)peerIds.Count;
        var offset = HeaderSize + 1;
        foreach (var peerId in peerIds)
        {
            BinaryPrimitives.WriteUInt16BigEndian(frame.AsSpan(offset), peerId);
            offset += sizeof(ushort);
        }

        payload.CopyTo(frame.AsSpan(offset));
        return frame;
    }

    #endregion
}
