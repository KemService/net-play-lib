namespace NetPlayLib.GameMatchMaking;

public abstract record MatchmakingEvent;

public sealed record UnknownMatchmakingEvent(byte Opcode, System.Text.Json.JsonElement Data) : MatchmakingEvent
{
    public override string ToString() => nameof(UnknownMatchmakingEvent);
}
