namespace NetPlayLib.AccountService;

/// <summary>
/// The result of an account deletion request.
/// </summary>
/// <param name="ArchivedAt">When the account was archived.</param>
/// <param name="DeletableAt">From when the account may be deleted permanently.</param>
/// <param name="AppleRevoked">Whether the Sign in with Apple authorization was revoked.</param>
public sealed record AccountDeletionResult(DateTimeOffset ArchivedAt, DateTimeOffset DeletableAt, bool AppleRevoked);
