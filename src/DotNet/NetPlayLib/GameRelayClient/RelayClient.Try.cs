using System.Text.Json;
using NetPlayLib.GameRelay.Connection;
using NetPlayLib.GameRelay.Events;
using NetPlayLib.GameRelay.Protocol;
using NetPlayLib.GameRelay.Room;

namespace NetPlayLib.GameRelay;

public partial class RelayClient
{
    #region Match

    /// <inheritdoc cref="TryStartMatchAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public RelayResult TryStartMatch() =>
        Task.Run(() => TryStartMatchAsync()).GetAwaiter().GetResult();

    /// <summary><see cref="StartMatchAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<RelayResult> TryStartMatchAsync(CancellationToken cancellationToken = default) =>
        RelayResult.RunAsync(() => StartMatchAsync(cancellationToken));

    /// <inheritdoc cref="TryUpdateUserDataAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public RelayResult TryUpdateUserData(string playerId, JsonElement userData) =>
        Task.Run(() => TryUpdateUserDataAsync(playerId, userData)).GetAwaiter().GetResult();

    /// <summary><see cref="UpdateUserDataAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<RelayResult> TryUpdateUserDataAsync(string playerId, JsonElement userData,
        CancellationToken cancellationToken = default) =>
        RelayResult.RunAsync(() => UpdateUserDataAsync(playerId, userData, cancellationToken));

    #endregion

    #region Room management

    /// <inheritdoc cref="TryLockRoomAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public RelayResult TryLockRoom() =>
        Task.Run(() => TryLockRoomAsync()).GetAwaiter().GetResult();

    /// <summary><see cref="LockRoomAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<RelayResult> TryLockRoomAsync(CancellationToken cancellationToken = default) =>
        RelayResult.RunAsync(() => LockRoomAsync(cancellationToken));

    /// <inheritdoc cref="TryUnlockRoomAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public RelayResult TryUnlockRoom() =>
        Task.Run(() => TryUnlockRoomAsync()).GetAwaiter().GetResult();

    /// <summary><see cref="UnlockRoomAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<RelayResult> TryUnlockRoomAsync(CancellationToken cancellationToken = default) =>
        RelayResult.RunAsync(() => UnlockRoomAsync(cancellationToken));

    /// <inheritdoc cref="TryKickAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public RelayResult TryKick(ushort targetPeerId, string? reason = null) =>
        Task.Run(() => TryKickAsync(targetPeerId, reason)).GetAwaiter().GetResult();

    /// <summary><see cref="KickAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<RelayResult> TryKickAsync(ushort targetPeerId, string? reason = null,
        CancellationToken cancellationToken = default) =>
        RelayResult.RunAsync(() => KickAsync(targetPeerId, reason, cancellationToken));

    /// <inheritdoc cref="TryCloseRoomAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public RelayResult TryCloseRoom() =>
        Task.Run(() => TryCloseRoomAsync()).GetAwaiter().GetResult();

    /// <summary><see cref="CloseRoomAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<RelayResult> TryCloseRoomAsync(CancellationToken cancellationToken = default) =>
        RelayResult.RunAsync(() => CloseRoomAsync(cancellationToken));

    /// <inheritdoc cref="TryRotateInviteCodeAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public RelayResult<string> TryRotateInviteCode() =>
        Task.Run(() => TryRotateInviteCodeAsync()).GetAwaiter().GetResult();

    /// <summary><see cref="RotateInviteCodeAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<RelayResult<string>> TryRotateInviteCodeAsync(CancellationToken cancellationToken = default) =>
        RelayResult.RunAsync(() => RotateInviteCodeAsync(cancellationToken));

    #endregion

    #region Gameplay

    /// <inheritdoc cref="TrySendToMasterAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public RelayResult TrySendToMaster(ReadOnlyMemory<byte> payload) =>
        Task.Run(() => TrySendToMasterAsync(payload)).GetAwaiter().GetResult();

    /// <summary><see cref="SendToMasterAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<RelayResult> TrySendToMasterAsync(ReadOnlyMemory<byte> payload,
        CancellationToken cancellationToken = default) =>
        RelayResult.RunAsync(() => SendToMasterAsync(payload, cancellationToken));

    /// <inheritdoc cref="TrySendToPeerAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public RelayResult TrySendToPeer(ushort peerId, ReadOnlyMemory<byte> payload) =>
        Task.Run(() => TrySendToPeerAsync(peerId, payload)).GetAwaiter().GetResult();

    /// <summary><see cref="SendToPeerAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<RelayResult> TrySendToPeerAsync(ushort peerId, ReadOnlyMemory<byte> payload,
        CancellationToken cancellationToken = default) =>
        RelayResult.RunAsync(() => SendToPeerAsync(peerId, payload, cancellationToken));

    /// <inheritdoc cref="TryBroadcastAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public RelayResult TryBroadcast(ReadOnlyMemory<byte> payload) =>
        Task.Run(() => TryBroadcastAsync(payload)).GetAwaiter().GetResult();

    /// <summary><see cref="BroadcastAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<RelayResult> TryBroadcastAsync(ReadOnlyMemory<byte> payload,
        CancellationToken cancellationToken = default) =>
        RelayResult.RunAsync(() => BroadcastAsync(payload, cancellationToken));

    /// <inheritdoc cref="TryMulticastAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public RelayResult TryMulticast(IReadOnlyCollection<ushort> peerIds, ReadOnlyMemory<byte> payload) =>
        Task.Run(() => TryMulticastAsync(peerIds, payload)).GetAwaiter().GetResult();

    /// <summary><see cref="MulticastAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<RelayResult> TryMulticastAsync(IReadOnlyCollection<ushort> peerIds, ReadOnlyMemory<byte> payload,
        CancellationToken cancellationToken = default) =>
        RelayResult.RunAsync(() => MulticastAsync(peerIds, payload, cancellationToken));

    /// <inheritdoc cref="TrySendPrivateAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public RelayResult TrySendPrivate(ushort peerId, ReadOnlyMemory<byte> payload) =>
        Task.Run(() => TrySendPrivateAsync(peerId, payload)).GetAwaiter().GetResult();

    /// <summary><see cref="SendPrivateAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<RelayResult> TrySendPrivateAsync(ushort peerId, ReadOnlyMemory<byte> payload,
        CancellationToken cancellationToken = default) =>
        RelayResult.RunAsync(() => SendPrivateAsync(peerId, payload, cancellationToken));

    #endregion

    #region Chat

    /// <inheritdoc cref="TrySendChatAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public RelayResult TrySendChat(string message) =>
        Task.Run(() => TrySendChatAsync(message)).GetAwaiter().GetResult();

    /// <summary><see cref="SendChatAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<RelayResult> TrySendChatAsync(string message, CancellationToken cancellationToken = default) =>
        RelayResult.RunAsync(() => SendChatAsync(message, cancellationToken));

    /// <inheritdoc cref="TrySendPrivateChatAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public RelayResult TrySendPrivateChat(ushort targetPeerId, string message) =>
        Task.Run(() => TrySendPrivateChatAsync(targetPeerId, message)).GetAwaiter().GetResult();

    /// <summary><see cref="SendPrivateChatAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<RelayResult> TrySendPrivateChatAsync(ushort targetPeerId, string message,
        CancellationToken cancellationToken = default) =>
        RelayResult.RunAsync(() => SendPrivateChatAsync(targetPeerId, message, cancellationToken));

    #endregion

    #region Joining

    /// <inheritdoc cref="TryJoinMatchAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public static RelayResult<RelayClient> TryJoinMatch(RelayOptions options, string joinToken) =>
        Task.Run(() => TryJoinMatchAsync(options, joinToken)).GetAwaiter().GetResult();

    /// <summary><see cref="JoinMatchAsync"/> that reports a failure in the result instead of throwing.</summary>
    public static Task<RelayResult<RelayClient>> TryJoinMatchAsync(RelayOptions options, string joinToken,
        CancellationToken cancellationToken = default) =>
        RelayResult.RunAsync(() => JoinMatchAsync(options, joinToken, cancellationToken));

    /// <inheritdoc cref="TryJoinDirectMasterAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public static RelayResult<RelayClient> TryJoinDirectMaster(RelayOptions options, string joinToken) =>
        Task.Run(() => TryJoinDirectMasterAsync(options, joinToken)).GetAwaiter().GetResult();

    /// <summary><see cref="JoinDirectMasterAsync"/> that reports a failure in the result instead of throwing.</summary>
    public static Task<RelayResult<RelayClient>> TryJoinDirectMasterAsync(RelayOptions options, string joinToken,
        CancellationToken cancellationToken = default) =>
        RelayResult.RunAsync(() => JoinDirectMasterAsync(options, joinToken, cancellationToken));

    /// <inheritdoc cref="TryJoinDirectGuestAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public static RelayResult<RelayClient> TryJoinDirectGuest(RelayOptions options, string inviteCode) =>
        Task.Run(() => TryJoinDirectGuestAsync(options, inviteCode)).GetAwaiter().GetResult();

    /// <summary><see cref="JoinDirectGuestAsync"/> that reports a failure in the result instead of throwing.</summary>
    public static Task<RelayResult<RelayClient>> TryJoinDirectGuestAsync(RelayOptions options, string inviteCode,
        CancellationToken cancellationToken = default) =>
        RelayResult.RunAsync(() => JoinDirectGuestAsync(options, inviteCode, cancellationToken));

    /// <inheritdoc cref="TryReconnectAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public static RelayResult<RelayClient> TryReconnect(RelayOptions options, string reconnectToken) =>
        Task.Run(() => TryReconnectAsync(options, reconnectToken)).GetAwaiter().GetResult();

    /// <summary><see cref="ReconnectAsync"/> that reports a failure in the result instead of throwing.</summary>
    public static Task<RelayResult<RelayClient>> TryReconnectAsync(RelayOptions options, string reconnectToken,
        CancellationToken cancellationToken = default) =>
        RelayResult.RunAsync(() => ReconnectAsync(options, reconnectToken, cancellationToken));

    #endregion

    #region Latency

    /// <inheritdoc cref="TryPingAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public RelayResult<TimeSpan> TryPing() =>
        Task.Run(() => TryPingAsync()).GetAwaiter().GetResult();

    /// <summary><see cref="PingAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<RelayResult<TimeSpan>> TryPingAsync(CancellationToken cancellationToken = default) =>
        RelayResult.RunAsync(() => PingAsync(cancellationToken));

    #endregion

    #region Disposal

    /// <inheritdoc cref="TryLeaveAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public RelayResult TryLeave() =>
        Task.Run(() => TryLeaveAsync()).GetAwaiter().GetResult();

    /// <summary><see cref="LeaveAsync"/> that reports a failure in the result instead of throwing.</summary>
    public Task<RelayResult> TryLeaveAsync(CancellationToken cancellationToken = default) =>
        RelayResult.RunAsync(() => LeaveAsync(cancellationToken));

    #endregion

    #region Events

    /// <inheritdoc cref="TryReadEventsAsync"/>
    /// <remarks>Blocks the calling thread until the events end.</remarks>
    public RelayResult TryReadEvents(Action<RelayEvent> handler)
    {
        try
        {
            foreach (var message in ReadEvents())
                handler(message);
            return new RelayResult(null);
        }
        catch (Exception error)
        {
            return new RelayResult(error);
        }
    }

    /// <summary>
    /// Passes every event to <paramref name="handler"/> until the connection ends, and reports how it ended
    /// instead of throwing. An exception from the handler also ends the reading and is reported.
    /// </summary>
    public async Task<RelayResult> TryReadEventsAsync(Func<RelayEvent, Task> handler,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await foreach (var message in ReadEventsAsync(cancellationToken))
                await handler(message);
            return new RelayResult(null);
        }
        catch (Exception error)
        {
            return new RelayResult(error);
        }
    }

    #endregion
}
