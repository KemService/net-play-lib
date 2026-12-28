namespace NetPlayLib.AccountService.Profile;

/// <summary>
/// The profile values to change. Leave a value null to keep it.
/// </summary>
/// <param name="DisplayName">The new display name.</param>
/// <param name="Email">The new email address.</param>
public sealed record ProfileUpdate(string? DisplayName = null, string? Email = null);
