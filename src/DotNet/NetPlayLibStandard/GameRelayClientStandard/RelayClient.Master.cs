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

    /// <summary>Master of a Direct room: starts the match. Matchmaking rooms start by themselves.</summary>
    public Task StartMatchAsync(CancellationToken cancellationToken = default) =>
        connection.CommandAsync(RelayOpcode.StartMatch, new { }, cancellationToken);

    /// <inheritdoc cref="UpdateUserDataAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void UpdateUserData(string playerId, JToken userData) =>
        Task.Run(() => UpdateUserDataAsync(playerId, userData)).GetAwaiter().GetResult();

    /// <summary>Master of a Matchmaking room: replaces one player's whole <c>user_data</c> object.</summary>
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

    /// <summary>Master only: stops new guests from joining.</summary>
    public Task LockRoomAsync(CancellationToken cancellationToken = default) =>
        connection.CommandAsync(RelayOpcode.LockRoom, new { }, cancellationToken);

    /// <inheritdoc cref="UnlockRoomAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void UnlockRoom() =>
        Task.Run(() => UnlockRoomAsync()).GetAwaiter().GetResult();

    /// <summary>Master only: allows guests to join again.</summary>
    public Task UnlockRoomAsync(CancellationToken cancellationToken = default) =>
        connection.CommandAsync(RelayOpcode.UnlockRoom, new { }, cancellationToken);

    /// <inheritdoc cref="KickAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Kick(ushort targetPeerId, string? reason = null) =>
        Task.Run(() => KickAsync(targetPeerId, reason)).GetAwaiter().GetResult();

    /// <summary>Master only: removes another player.</summary>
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

    /// <summary>Master only: ends the room for everyone.</summary>
    public Task CloseRoomAsync(CancellationToken cancellationToken = default) =>
        connection.CommandAsync(RelayOpcode.CloseRoom, new { }, cancellationToken);

    /// <inheritdoc cref="RotateInviteCodeAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public string RotateInviteCode() =>
        Task.Run(() => RotateInviteCodeAsync()).GetAwaiter().GetResult();

    /// <summary>Master of a Direct room, before the start: replaces the invite code and returns the new one.</summary>
    public async Task<string> RotateInviteCodeAsync(CancellationToken cancellationToken = default)
    {
        var data = await connection.CommandAsync(RelayOpcode.RotateInviteCode, new { }, cancellationToken)
            .ConfigureAwait(false);
        return RelayJson.Read<InviteCodeResult>(data
            ?? throw new InvalidDataException("Missing the new invite code.")).InviteCode;
    }

    #endregion
}
