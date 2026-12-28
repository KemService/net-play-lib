namespace NetPlayLib.AccountService.Identity;

/// <summary>
/// The sign-in methods of an account.
/// </summary>
/// <param name="HasPassword">Whether a password is set.</param>
/// <param name="Providers">The linked social providers.</param>
/// <param name="IsGuest">Whether the account is a guest account.</param>
public sealed record IdentityInfo(bool HasPassword, IReadOnlyList<string> Providers, bool IsGuest);
