using System.Text.Json;

namespace NetPlayLib.GameRelay.Events;

/// <summary>
/// Base type of the events read from <see cref="RelayClient.ReadEventsAsync"/>.
/// </summary>
public abstract record RelayEvent;

/// <summary>
/// A player joined or came back.
/// </summary>
/// <param name="PeerId">The player's peer ID.</param>
/// <param name="PlayerId">The Matchmaking user ID, or null.</param>
/// <param name="Team">The team, or null.</param>
/// <param name="Reason">Why, as named by the server.</param>
public sealed record PeerJoined(ushort PeerId, string? PlayerId, int? Team, string Reason) : RelayEvent;

/// <summary>
/// A player disconnected or left.
/// </summary>
/// <param name="PeerId">The player's peer ID.</param>
/// <param name="Reason">Why; <c>disconnected</c> means the seat is still reserved.</param>
public sealed record PeerLeft(ushort PeerId, string Reason) : RelayEvent;

/// <summary>
/// The room got its first Master.
/// </summary>
/// <param name="MasterPeerId">The Master.</param>
/// <param name="Reason">Why, as named by the server.</param>
public sealed record MasterAssigned(ushort MasterPeerId, string Reason) : RelayEvent;

/// <summary>
/// The Master changed.
/// </summary>
/// <param name="OldMasterPeerId">The previous Master.</param>
/// <param name="MasterPeerId">The new Master.</param>
/// <param name="Reason">Why, as named by the server.</param>
public sealed record MasterChanged(ushort OldMasterPeerId, ushort MasterPeerId, string Reason) : RelayEvent;

/// <summary>
/// The room ended.
/// </summary>
/// <param name="Reason">Why, as named by the server.</param>
public sealed record RoomClosed(string Reason) : RelayEvent;

/// <summary>
/// You were removed from the room.
/// </summary>
/// <param name="MasterPeerId">Who removed you.</param>
/// <param name="Reason">The Master's text. Sanitize it before showing.</param>
public sealed record Kicked(ushort MasterPeerId, string Reason) : RelayEvent;

/// <summary>
/// The room was locked or unlocked.
/// </summary>
/// <param name="Locked">Whether new guests are refused.</param>
/// <param name="MasterPeerId">Who changed it.</param>
public sealed record RoomLockChanged(bool Locked, ushort MasterPeerId) : RelayEvent;

/// <summary>
/// The match started.
/// </summary>
/// <param name="StartedAt">When.</param>
public sealed record MatchStarted(DateTimeOffset StartedAt) : RelayEvent;

/// <summary>
/// The invite code was replaced.
/// </summary>
/// <param name="InviteCode">The new code. It is a secret.</param>
public sealed record InviteCodeChanged(string InviteCode) : RelayEvent
{
    #region Methods

    /// <summary>
    /// Returns the type name only, so that no secret reaches a log.
    /// </summary>
    public override string ToString() => nameof(InviteCodeChanged);

    #endregion
}

/// <summary>
/// A chat message. The text is untrusted.
/// </summary>
/// <param name="SenderPeerId">Who sent it.</param>
/// <param name="Scope"><c>room</c> or <c>private</c>.</param>
/// <param name="Message">The text.</param>
public sealed record ChatMessage(ushort SenderPeerId, string Scope, string Message) : RelayEvent
{
    #region Methods

    /// <summary>
    /// Returns the type name only, so that chat does not reach a log.
    /// </summary>
    public override string ToString() => nameof(ChatMessage);

    #endregion
}

/// <summary>
/// A player's <c>user_data</c>. <see cref="ErrorCode"/> is set when it did not fit in a frame.
/// </summary>
/// <param name="PlayerId">The player.</param>
/// <param name="UserData">The data, or null when it could not be sent.</param>
/// <param name="ErrorCode">The server's <c>error_code</c>, or null.</param>
public sealed record UserDataChanged(string PlayerId, JsonElement? UserData, string? ErrorCode) : RelayEvent
{
    #region Methods

    /// <summary>
    /// Returns the type name only, so that no data reaches a log.
    /// </summary>
    public override string ToString() => nameof(UserDataChanged);

    #endregion
}

/// <summary>
/// Game bytes from another peer. The payload is untrusted.
/// </summary>
/// <param name="SenderPeerId">Who sent it.</param>
/// <param name="Kind">How it was sent.</param>
/// <param name="Payload">The bytes.</param>
public sealed record GameMessage(ushort SenderPeerId, GameMessageKind Kind, ReadOnlyMemory<byte> Payload) : RelayEvent
{
    #region Methods

    /// <summary>
    /// Returns the type name only, so that no data reaches a log.
    /// </summary>
    public override string ToString() => nameof(GameMessage);

    #endregion
}

/// <summary>
/// How a game message was sent. The values are the protocol opcodes.
/// </summary>
public enum GameMessageKind : byte
{
    /// <summary>
    /// Sent to the Master.
    /// </summary>
    ToMaster = 0x20,
    /// <summary>
    /// Sent by the Master to you.
    /// </summary>
    ToPeer = 0x21,
    /// <summary>
    /// Sent by the Master to everyone.
    /// </summary>
    Broadcast = 0x22,
    /// <summary>
    /// Sent by the Master to a set of players.
    /// </summary>
    Multicast = 0x23,
    /// <summary>
    /// Sent by one player to you.
    /// </summary>
    Private = 0x24
}

/// <summary>
/// An error the server could not match to a command, such as a failed game frame. The connection stays open.
/// </summary>
/// <param name="Action">The command named by the server, if any.</param>
/// <param name="ErrorCode">The server's <c>error_code</c>.</param>
/// <param name="ErrorMessage">The server's message.</param>
public sealed record RelayProtocolError(string? Action, string? ErrorCode, string? ErrorMessage) : RelayEvent
{
    #region Methods

    /// <summary>
    /// Returns the type name only.
    /// </summary>
    public override string ToString() => nameof(RelayProtocolError);

    #endregion
}

/// <summary>
/// An event this library version does not know.
/// </summary>
/// <param name="Opcode">The protocol opcode.</param>
/// <param name="Data">The raw event data. Untrusted.</param>
public sealed record UnknownRelayEvent(byte Opcode, JsonElement Data) : RelayEvent
{
    #region Methods

    /// <summary>
    /// Returns the type name only, so that no data reaches a log.
    /// </summary>
    public override string ToString() => nameof(UnknownRelayEvent);

    #endregion
}
