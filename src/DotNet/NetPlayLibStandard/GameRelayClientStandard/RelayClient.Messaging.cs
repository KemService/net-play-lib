using NetPlayLib.GameRelay.Protocol;

namespace NetPlayLib.GameRelay;

public sealed partial class RelayClient
{
    #region Gameplay

    /// <inheritdoc cref="SendToMasterAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void SendToMaster(ReadOnlyMemory<byte> payload) =>
        Task.Run(() => SendToMasterAsync(payload)).GetAwaiter().GetResult();

    /// <summary>
    /// Sends game bytes to the Master. Any peer except the Master may send.
    /// </summary>
    /// <param name="payload">Your own bytes.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="RelayClosedException">The connection dropped.</exception>
    /// <exception cref="System.IO.IOException">The connection is already closed.</exception>
    /// <exception cref="System.ArgumentException">The frame exceeds <see cref="RelayOptions.MaxPacketSizeBytes"/>.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/> before the frame was sent.</exception>
    public Task SendToMasterAsync(ReadOnlyMemory<byte> payload, CancellationToken cancellationToken = default) =>
        connection.SendAsync(RelayFrameCodec.Frame(RelayOpcode.RelayToMaster, 0, payload.Span), cancellationToken);

    /// <inheritdoc cref="SendToPeerAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void SendToPeer(ushort peerId, ReadOnlyMemory<byte> payload) =>
        Task.Run(() => SendToPeerAsync(peerId, payload)).GetAwaiter().GetResult();

    /// <summary>
    /// Master only: sends game bytes to one player.
    /// </summary>
    /// <param name="peerId">The player's peer ID.</param>
    /// <param name="payload">Your own bytes.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="peerId"/> is zero.</exception>
    /// <exception cref="RelayClosedException">The connection dropped.</exception>
    /// <exception cref="System.IO.IOException">The connection is already closed.</exception>
    /// <exception cref="System.ArgumentException">The frame exceeds <see cref="RelayOptions.MaxPacketSizeBytes"/>.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/> before the frame was sent.</exception>
    public Task SendToPeerAsync(ushort peerId, ReadOnlyMemory<byte> payload,
        CancellationToken cancellationToken = default)
    {
        if (peerId == 0)
            throw new ArgumentOutOfRangeException(nameof(peerId));
        return connection.SendAsync(RelayFrameCodec.Frame(RelayOpcode.RelayToPeer, peerId, payload.Span),
            cancellationToken);
    }

    /// <inheritdoc cref="BroadcastAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Broadcast(ReadOnlyMemory<byte> payload) =>
        Task.Run(() => BroadcastAsync(payload)).GetAwaiter().GetResult();

    /// <summary>
    /// Master only: sends game bytes to every other connected player.
    /// </summary>
    /// <param name="payload">Your own bytes.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="RelayClosedException">The connection dropped.</exception>
    /// <exception cref="System.IO.IOException">The connection is already closed.</exception>
    /// <exception cref="System.ArgumentException">The frame exceeds <see cref="RelayOptions.MaxPacketSizeBytes"/>.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/> before the frame was sent.</exception>
    public Task BroadcastAsync(ReadOnlyMemory<byte> payload, CancellationToken cancellationToken = default) =>
        connection.SendAsync(RelayFrameCodec.Frame(RelayOpcode.RelayBroadcast, 0, payload.Span), cancellationToken);

    /// <inheritdoc cref="MulticastAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Multicast(IReadOnlyCollection<ushort> peerIds, ReadOnlyMemory<byte> payload) =>
        Task.Run(() => MulticastAsync(peerIds, payload)).GetAwaiter().GetResult();

    /// <summary>
    /// Master only: sends game bytes to a chosen set of players.
    /// </summary>
    /// <param name="peerIds">Between 1 and 255 non-zero peer IDs.</param>
    /// <param name="payload">Your own bytes.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="System.ArgumentException"><paramref name="peerIds"/> is empty, too long or contains zero. The frame exceeds <see cref="RelayOptions.MaxPacketSizeBytes"/>.</exception>
    /// <exception cref="RelayClosedException">The connection dropped.</exception>
    /// <exception cref="System.IO.IOException">The connection is already closed.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/> before the frame was sent.</exception>
    public Task MulticastAsync(IReadOnlyCollection<ushort> peerIds, ReadOnlyMemory<byte> payload,
        CancellationToken cancellationToken = default) =>
        connection.SendAsync(RelayFrameCodec.Multicast(peerIds, payload.Span), cancellationToken);

    /// <inheritdoc cref="SendPrivateAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void SendPrivate(ushort peerId, ReadOnlyMemory<byte> payload) =>
        Task.Run(() => SendPrivateAsync(peerId, payload)).GetAwaiter().GetResult();

    /// <summary>
    /// Sends game bytes to one other player without going through the Master.
    /// </summary>
    /// <param name="peerId">The player's peer ID.</param>
    /// <param name="payload">Your own bytes.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="peerId"/> is zero.</exception>
    /// <exception cref="RelayClosedException">The connection dropped.</exception>
    /// <exception cref="System.IO.IOException">The connection is already closed.</exception>
    /// <exception cref="System.ArgumentException">The frame exceeds <see cref="RelayOptions.MaxPacketSizeBytes"/>.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/> before the frame was sent.</exception>
    public Task SendPrivateAsync(ushort peerId, ReadOnlyMemory<byte> payload,
        CancellationToken cancellationToken = default)
    {
        if (peerId == 0)
            throw new ArgumentOutOfRangeException(nameof(peerId));
        return connection.SendAsync(RelayFrameCodec.Frame(RelayOpcode.RelayPeerPrivate, peerId, payload.Span),
            cancellationToken);
    }

    #endregion

    #region Chat

    /// <inheritdoc cref="SendChatAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void SendChat(string message) =>
        Task.Run(() => SendChatAsync(message)).GetAwaiter().GetResult();

    /// <summary>
    /// Sends text to the other players.
    /// </summary>
    /// <param name="message">The text.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="System.ArgumentNullException"><paramref name="message"/> is null.</exception>
    /// <exception cref="RelayException">The server rejected the command, for example <c>NOT_MASTER</c>. Match on <see cref="RelayException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="RelayOptions.RequestTimeout"/>.</exception>
    /// <exception cref="RelayClosedException">The connection dropped.</exception>
    /// <exception cref="System.IO.IOException">The connection is already closed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.ArgumentException">The frame exceeds <see cref="RelayOptions.MaxPacketSizeBytes"/>.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>.</exception>
    public Task SendChatAsync(string message, CancellationToken cancellationToken = default)
    {
        if (message is null)
            throw new ArgumentNullException(nameof(message));
        return connection.CommandAsync(RelayOpcode.ChatBroadcast, new { message }, cancellationToken);
    }

    /// <inheritdoc cref="SendPrivateChatAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void SendPrivateChat(ushort targetPeerId, string message) =>
        Task.Run(() => SendPrivateChatAsync(targetPeerId, message)).GetAwaiter().GetResult();

    /// <summary>
    /// Sends text to one player.
    /// </summary>
    /// <param name="targetPeerId">The player's peer ID.</param>
    /// <param name="message">The text.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="targetPeerId"/> is zero.</exception>
    /// <exception cref="System.ArgumentNullException"><paramref name="message"/> is null.</exception>
    /// <exception cref="RelayException">The server rejected the command, for example <c>NOT_MASTER</c>. Match on <see cref="RelayException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="RelayOptions.RequestTimeout"/>.</exception>
    /// <exception cref="RelayClosedException">The connection dropped.</exception>
    /// <exception cref="System.IO.IOException">The connection is already closed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.ArgumentException">The frame exceeds <see cref="RelayOptions.MaxPacketSizeBytes"/>.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>.</exception>
    public Task SendPrivateChatAsync(ushort targetPeerId, string message,
        CancellationToken cancellationToken = default)
    {
        if (targetPeerId == 0)
            throw new ArgumentOutOfRangeException(nameof(targetPeerId));
        if (message is null)
            throw new ArgumentNullException(nameof(message));
        return connection.CommandAsync(RelayOpcode.ChatPrivate, new { targetPeerId, message }, cancellationToken);
    }

    #endregion
}
