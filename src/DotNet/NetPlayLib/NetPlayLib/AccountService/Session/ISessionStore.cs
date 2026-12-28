namespace NetPlayLib.AccountService.Session;

/// <summary>Application-owned storage for one session. Protect token values and replace the record atomically.</summary>
public interface ISessionStore
{
    ValueTask<SessionData?> LoadAsync(CancellationToken cancellationToken = default);
    ValueTask SaveAsync(SessionData session, CancellationToken cancellationToken = default);
    ValueTask DeleteAsync(CancellationToken cancellationToken = default);
}

