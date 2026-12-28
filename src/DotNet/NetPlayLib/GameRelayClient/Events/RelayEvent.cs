using System.Text.Json;

namespace NetPlayLib.GameRelay.Events;

public abstract record RelayEvent;

public sealed record PeerJoined(ushort PeerId, string? PlayerId, int? Team, string Reason) : RelayEvent;

public sealed record PeerLeft(ushort PeerId, string Reason) : RelayEvent;

public sealed record MasterAssigned(ushort MasterPeerId, string Reason) : RelayEvent;

public sealed record MasterChanged(ushort OldMasterPeerId, ushort MasterPeerId, string Reason) : RelayEvent;

public sealed record RoomClosed(string Reason) : RelayEvent;

public sealed record Kicked(ushort MasterPeerId, string Reason) : RelayEvent;

public sealed record RoomLockChanged(bool Locked, ushort MasterPeerId) : RelayEvent;

public sealed record MatchStarted(DateTimeOffset StartedAt) : RelayEvent;

public sealed record InviteCodeChanged(string InviteCode) : RelayEvent
{
    #region Methods

    public override string ToString() => nameof(InviteCodeChanged);

    #endregion
}

public sealed record ChatMessage(ushort SenderPeerId, string Scope, string Message) : RelayEvent
{
    #region Methods

    public override string ToString() => nameof(ChatMessage);

    #endregion
}

/// <summary>A player's <c>user_data</c>. <see cref="ErrorCode"/> is set when it did not fit in a frame.</summary>
public sealed record UserDataChanged(string PlayerId, JsonElement? UserData, string? ErrorCode) : RelayEvent
{
    #region Methods

    public override string ToString() => nameof(UserDataChanged);

    #endregion
}

/// <summary>Game bytes from another peer. The payload is untrusted.</summary>
public sealed record GameMessage(ushort SenderPeerId, GameMessageKind Kind, ReadOnlyMemory<byte> Payload) : RelayEvent
{
    #region Methods

    public override string ToString() => nameof(GameMessage);

    #endregion
}

/// <summary>How a game message was sent. The values are the protocol opcodes.</summary>
public enum GameMessageKind : byte
{
    ToMaster = 0x20,
    ToPeer = 0x21,
    Broadcast = 0x22,
    Multicast = 0x23,
    Private = 0x24
}

/// <summary>An error the server could not match to a command, such as a failed game frame.</summary>
public sealed record RelayProtocolError(string? Action, string? ErrorCode, string? ErrorMessage) : RelayEvent
{
    #region Methods

    public override string ToString() => nameof(RelayProtocolError);

    #endregion
}

public sealed record UnknownRelayEvent(byte Opcode, JsonElement Data) : RelayEvent
{
    #region Methods

    public override string ToString() => nameof(UnknownRelayEvent);

    #endregion
}
