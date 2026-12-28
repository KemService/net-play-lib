namespace NetPlayLib.AccountService;

/// <summary>
/// Whether a <see cref="User"/> can still call the Account Service.
/// </summary>
public enum AccountSessionStatus
{
    /// <summary>
    /// The session is usable.
    /// </summary>
    SignedIn,
    /// <summary>
    /// The app signed out, or the current session was revoked or the account deletion requested.
    /// </summary>
    SignedOut,
    /// <summary>
    /// The server no longer accepts the session. Sign in again.
    /// </summary>
    AuthenticationRequired
}

