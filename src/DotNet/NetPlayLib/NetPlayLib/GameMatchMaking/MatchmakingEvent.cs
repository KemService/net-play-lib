namespace NetPlayLib.GameMatchMaking;

public abstract record MatchmakingEvent;

/// <summary>An error the server could not match to a command. The connection stays open.</summary>
public sealed record MatchmakingProtocolError(string? Action, string? ErrorCode, string? ErrorMessage) : MatchmakingEvent
{
    #region Methods

    public override string ToString() => nameof(MatchmakingProtocolError);

    #endregion
}

public sealed record UnknownMatchmakingEvent(byte Opcode, System.Text.Json.JsonElement Data) : MatchmakingEvent
{
    #region Methods

    public override string ToString() => nameof(UnknownMatchmakingEvent);

    #endregion
}
