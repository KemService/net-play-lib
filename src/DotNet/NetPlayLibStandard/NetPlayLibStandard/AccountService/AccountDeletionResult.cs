namespace NetPlayLib.AccountService;

public sealed record AccountDeletionResult(DateTimeOffset ArchivedAt, DateTimeOffset DeletableAt, bool AppleRevoked);
