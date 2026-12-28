namespace NetPlayLib.GameMatchMaking.Solo;

public sealed record MatchQueued(string TicketId, string GameCode, string Mode, string Region, int MaxWaitSec, long QueuedAt) : MatchmakingEvent;

public sealed record MatchCanceled(string TicketId, string Reason) : MatchmakingEvent;

public sealed record MatchFailed(string TicketId, string ErrorCode, string ErrorMessage) : MatchmakingEvent;
