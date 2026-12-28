namespace NetPlayLib.GameMatchMaking;

/// <summary>Send <see cref="ModeId"/> as the mode of a match; <see cref="DisplayName"/> is only for showing to players.</summary>
public sealed record MatchmakingMode(string ModeId, string DisplayName);
