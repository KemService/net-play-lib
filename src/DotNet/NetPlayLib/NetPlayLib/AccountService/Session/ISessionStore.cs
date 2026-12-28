namespace NetPlayLib.AccountService.Session;

/// <summary>
/// Saves the session on the device so that the player stays signed in. Implement it with storage that protects secrets. An exception thrown here reaches the caller of the library method that triggered it.
/// </summary>
public interface ISessionStore
{
    #region Session storage

    /// <summary>
    /// Returns the saved session, or null when there is none.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    ValueTask<SessionData?> LoadAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves the session, replacing the previous one.
    /// </summary>
    /// <param name="session">The session to save.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    ValueTask SaveAsync(SessionData session, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes the saved session.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    ValueTask DeleteAsync(CancellationToken cancellationToken = default);

    #endregion
}

