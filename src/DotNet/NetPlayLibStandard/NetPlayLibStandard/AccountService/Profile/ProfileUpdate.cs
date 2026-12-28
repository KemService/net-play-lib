namespace NetPlayLib.AccountService.Profile;

/// <summary>Omit a field with null, or clear its value with an empty string.</summary>
public sealed record ProfileUpdate(string? DisplayName = null, string? Email = null);
