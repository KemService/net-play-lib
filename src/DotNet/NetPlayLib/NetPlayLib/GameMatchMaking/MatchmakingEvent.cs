namespace NetPlayLib.GameMatchMaking;

/// <summary>
/// Base type of the events read from <see cref="MatchmakingClient.ReadEventsAsync"/>.
/// </summary>
public abstract record MatchmakingEvent;

/// <summary>
/// An error the server could not match to a command. The connection stays open.
/// </summary>
/// <param name="Action">The command named by the server, if any.</param>
/// <param name="ErrorCode">The server's <c>error_code</c>.</param>
/// <param name="ErrorMessage">The server's message.</param>
public sealed record MatchmakingProtocolError(string? Action, string? ErrorCode, string? ErrorMessage) : MatchmakingEvent
{
    #region Methods

    /// <summary>
    /// Returns the type name only.
    /// </summary>
    public override string ToString() => nameof(MatchmakingProtocolError);

    #endregion
}

/// <summary>
/// An event this library version does not know.
/// </summary>
/// <param name="Opcode">The protocol opcode.</param>
/// <param name="Data">The raw event data. Untrusted.</param>
public sealed record UnknownMatchmakingEvent(byte Opcode, System.Text.Json.JsonElement Data) : MatchmakingEvent
{
    #region Methods

    /// <summary>
    /// Returns the type name only, so that no data reaches a log.
    /// </summary>
    public override string ToString() => nameof(UnknownMatchmakingEvent);

    #endregion
}
