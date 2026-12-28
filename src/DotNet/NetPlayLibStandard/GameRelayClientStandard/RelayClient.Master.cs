using Newtonsoft.Json.Linq;
using NetPlayLib.GameRelay.Protocol;

namespace NetPlayLib.GameRelay;

// The server disconnects a peer that keeps sending these without being Master; check State.IsMaster first.
public sealed partial class RelayClient
{
    #region Match

    /// <inheritdoc cref="StartMatchAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void StartMatch() =>
        Task.Run(() => StartMatchAsync()).GetAwaiter().GetResult();

    /// <summary>
    /// Master of a Direct room: starts the match. Matchmaking rooms start by themselves.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="RelayException">The server rejected the command, for example <c>NOT_MASTER</c>. Match on <see cref="RelayException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="RelayOptions.RequestTimeout"/>.</exception>
    /// <exception cref="RelayClosedException">The connection dropped.</exception>
    /// <exception cref="System.IO.IOException">The connection is already closed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.ArgumentException">The frame exceeds <see cref="RelayOptions.MaxPacketSizeBytes"/>.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>.</exception>
    public Task StartMatchAsync(CancellationToken cancellationToken = default) =>
        connection.CommandAsync(RelayOpcode.StartMatch, new { }, cancellationToken);

    /// <inheritdoc cref="UpdateUserDataAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void UpdateUserData(string playerId, JToken userData) =>
        Task.Run(() => UpdateUserDataAsync(playerId, userData)).GetAwaiter().GetResult();

    /// <summary>
    /// Master of a Matchmaking room: replaces one player's whole <c>user_data</c> object.
    /// </summary>
    /// <param name="playerId">The Matchmaking user ID of the player.</param>
    /// <param name="userData">The new data. Must be a JSON object.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="System.ArgumentException"><paramref name="playerId"/> is empty or <paramref name="userData"/> is not an object. The frame exceeds <see cref="RelayOptions.MaxPacketSizeBytes"/>.</exception>
    /// <exception cref="RelayException">The server rejected the command, for example <c>NOT_MASTER</c>. Match on <see cref="RelayException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="RelayOptions.RequestTimeout"/>.</exception>
    /// <exception cref="RelayClosedException">The connection dropped.</exception>
    /// <exception cref="System.IO.IOException">The connection is already closed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>.</exception>
    public Task UpdateUserDataAsync(string playerId, JToken userData,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(playerId))
            throw new ArgumentException("A non-empty value is required.", nameof(playerId));
        if (userData?.Type != JTokenType.Object)
            throw new ArgumentException("User data must be a JSON object.", nameof(userData));
        return connection.CommandAsync(RelayOpcode.UpdateUserData, new { playerId, userData }, cancellationToken);
    }

    #endregion

    #region Room management

    /// <inheritdoc cref="LockRoomAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void LockRoom() =>
        Task.Run(() => LockRoomAsync()).GetAwaiter().GetResult();

    /// <summary>
    /// Master only: stops new guests from joining.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="RelayException">The server rejected the command, for example <c>NOT_MASTER</c>. Match on <see cref="RelayException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="RelayOptions.RequestTimeout"/>.</exception>
    /// <exception cref="RelayClosedException">The connection dropped.</exception>
    /// <exception cref="System.IO.IOException">The connection is already closed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.ArgumentException">The frame exceeds <see cref="RelayOptions.MaxPacketSizeBytes"/>.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>.</exception>
    public Task LockRoomAsync(CancellationToken cancellationToken = default) =>
        connection.CommandAsync(RelayOpcode.LockRoom, new { }, cancellationToken);

    /// <inheritdoc cref="UnlockRoomAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void UnlockRoom() =>
        Task.Run(() => UnlockRoomAsync()).GetAwaiter().GetResult();

    /// <summary>
    /// Master only: allows guests to join again.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="RelayException">The server rejected the command, for example <c>NOT_MASTER</c>. Match on <see cref="RelayException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="RelayOptions.RequestTimeout"/>.</exception>
    /// <exception cref="RelayClosedException">The connection dropped.</exception>
    /// <exception cref="System.IO.IOException">The connection is already closed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.ArgumentException">The frame exceeds <see cref="RelayOptions.MaxPacketSizeBytes"/>.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>.</exception>
    public Task UnlockRoomAsync(CancellationToken cancellationToken = default) =>
        connection.CommandAsync(RelayOpcode.UnlockRoom, new { }, cancellationToken);

    /// <inheritdoc cref="KickAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Kick(ushort targetPeerId, string? reason = null) =>
        Task.Run(() => KickAsync(targetPeerId, reason)).GetAwaiter().GetResult();

    /// <summary>
    /// Master only: removes another player.
    /// </summary>
    /// <param name="targetPeerId">The player's peer ID.</param>
    /// <param name="reason">Text shown to the kicked player.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="targetPeerId"/> is zero.</exception>
    /// <exception cref="RelayException">The server rejected the command, for example <c>NOT_MASTER</c>. Match on <see cref="RelayException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="RelayOptions.RequestTimeout"/>.</exception>
    /// <exception cref="RelayClosedException">The connection dropped.</exception>
    /// <exception cref="System.IO.IOException">The connection is already closed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.ArgumentException">The frame exceeds <see cref="RelayOptions.MaxPacketSizeBytes"/>.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>.</exception>
    public Task KickAsync(ushort targetPeerId, string? reason = null, CancellationToken cancellationToken = default)
    {
        if (targetPeerId == 0)
            throw new ArgumentOutOfRangeException(nameof(targetPeerId));
        return connection.CommandAsync(RelayOpcode.KickPeer, new { targetPeerId, reason }, cancellationToken);
    }

    /// <inheritdoc cref="CloseRoomAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void CloseRoom() =>
        Task.Run(() => CloseRoomAsync()).GetAwaiter().GetResult();

    /// <summary>
    /// Master only: ends the room for everyone.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="RelayException">The server rejected the command, for example <c>NOT_MASTER</c>. Match on <see cref="RelayException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="RelayOptions.RequestTimeout"/>.</exception>
    /// <exception cref="RelayClosedException">The connection dropped.</exception>
    /// <exception cref="System.IO.IOException">The connection is already closed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.ArgumentException">The frame exceeds <see cref="RelayOptions.MaxPacketSizeBytes"/>.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>.</exception>
    public Task CloseRoomAsync(CancellationToken cancellationToken = default) =>
        connection.CommandAsync(RelayOpcode.CloseRoom, new { }, cancellationToken);

    /// <inheritdoc cref="RotateInviteCodeAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public string RotateInviteCode() =>
        Task.Run(() => RotateInviteCodeAsync()).GetAwaiter().GetResult();

    /// <summary>
    /// Master of a Direct room, before the start: replaces the invite code.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The new invite code. It is a secret.</returns>
    /// <exception cref="RelayException">The server rejected the command, for example <c>NOT_MASTER</c>. Match on <see cref="RelayException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="RelayOptions.RequestTimeout"/>.</exception>
    /// <exception cref="RelayClosedException">The connection dropped.</exception>
    /// <exception cref="System.IO.IOException">The connection is already closed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.ArgumentException">The frame exceeds <see cref="RelayOptions.MaxPacketSizeBytes"/>.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>.</exception>
    public async Task<string> RotateInviteCodeAsync(CancellationToken cancellationToken = default)
    {
        var data = await connection.CommandAsync(RelayOpcode.RotateInviteCode, new { }, cancellationToken)
            .ConfigureAwait(false);
        return RelayJson.Read<InviteCodeResult>(data
            ?? throw new InvalidDataException("Missing the new invite code.")).InviteCode;
    }

    #endregion
}
