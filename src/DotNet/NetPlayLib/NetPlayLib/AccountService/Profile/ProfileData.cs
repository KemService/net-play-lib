namespace NetPlayLib.AccountService.Profile;

public sealed record ProfileData(
    string Id,
    string Username,
    string DisplayName,
    string Email,
    DateTimeOffset CreatedAt,
    bool EmailVerified,
    bool IsGuest);

