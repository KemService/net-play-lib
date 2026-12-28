namespace NetPlayLib.GameMatchMaking;

/// <summary>
/// Send <see cref="ModeId"/> as the mode of a match; <see cref="DisplayName"/> is only for showing to players.
/// </summary>
/// <param name="ModeId">The mode identifier.</param>
/// <param name="DisplayName">The name to show.</param>
public sealed record MatchmakingMode(string ModeId, string DisplayName);
