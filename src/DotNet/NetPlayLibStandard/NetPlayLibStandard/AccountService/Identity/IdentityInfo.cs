namespace NetPlayLib.AccountService.Identity;

public sealed record IdentityInfo(bool HasPassword, IReadOnlyList<string> Providers, bool IsGuest);
