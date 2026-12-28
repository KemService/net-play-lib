namespace NetPlayLib.GameMatchMaking.Solo;

/// <summary>
/// You entered the queue.
/// </summary>
/// <param name="TicketId">The queue ticket.</param>
/// <param name="GameCode">The game.</param>
/// <param name="Mode">The mode.</param>
/// <param name="Region">The region.</param>
/// <param name="MaxWaitSec">Wait limit in seconds; 0 means no limit.</param>
/// <param name="QueuedAt">When you were queued, in Unix seconds.</param>
public sealed record MatchQueued(string TicketId, string GameCode, string Mode, string Region, int MaxWaitSec, long QueuedAt) : MatchmakingEvent;

/// <summary>
/// The search was canceled.
/// </summary>
/// <param name="TicketId">The queue ticket.</param>
/// <param name="Reason">Why, as named by the server.</param>
public sealed record MatchCanceled(string TicketId, string Reason) : MatchmakingEvent;

/// <summary>
/// The search ended without a match.
/// </summary>
/// <param name="TicketId">The queue ticket.</param>
/// <param name="ErrorCode">The server's <c>error_code</c>.</param>
/// <param name="ErrorMessage">The server's message.</param>
public sealed record MatchFailed(string TicketId, string ErrorCode, string ErrorMessage) : MatchmakingEvent;
