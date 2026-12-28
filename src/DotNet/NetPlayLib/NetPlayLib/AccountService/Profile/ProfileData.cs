namespace NetPlayLib.AccountService.Profile;

/// <summary>
/// The player's profile.
/// </summary>
/// <param name="Id">The user ID.</param>
/// <param name="Username">The sign-in name.</param>
/// <param name="DisplayName">The name shown to players.</param>
/// <param name="Email">The email address.</param>
/// <param name="CreatedAt">When the account was created.</param>
/// <param name="EmailVerified">Whether the email address is verified.</param>
/// <param name="IsGuest">Whether the account is a guest account.</param>
public sealed record ProfileData(
    string Id,
    string Username,
    string DisplayName,
    string Email,
    DateTimeOffset CreatedAt,
    bool EmailVerified,
    bool IsGuest);

