namespace NetPlayLib.AccountService.Session;

/// <summary>
/// A saved account session that can be passed back to the library without handling its tokens.
/// </summary>
public sealed partial class SavedSession
{
    #region Fields

    private readonly SessionData data;

    /// <summary>
    /// The Account Service that issued the session.
    /// </summary>
    public Uri AccountServiceUrl => data.AccountServiceUrl;
    /// <summary>
    /// Whether it can sign a guest account back in.
    /// </summary>
    public bool IsGuest => data.GuestToken is not null;
    internal string? GuestToken => data.GuestToken;

    #endregion

    #region Constructors

    internal SavedSession(SessionData data) => this.data = data;

    #endregion

    #region Loading

    /// <inheritdoc cref="LoadAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public static SavedSession? Load(ISessionStore sessionStore) =>
        Task.Run(() => LoadAsync(sessionStore)).GetAwaiter().GetResult();

    /// <summary>
    /// Reads the stored session.
    /// </summary>
    /// <remarks>An exception thrown by the session store is passed to the caller.</remarks>
    /// <param name="sessionStore">Where the session is saved.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The session, or null when nothing is stored.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="sessionStore"/> is null.</exception>
    public static async Task<SavedSession?> LoadAsync(ISessionStore sessionStore,
        CancellationToken cancellationToken = default)
    {
        if (sessionStore is null)
            throw new ArgumentNullException(nameof(sessionStore));
        var data = await sessionStore.LoadAsync(cancellationToken).ConfigureAwait(false);
        return data is null ? null : new SavedSession(data);
    }

    #endregion

    #region Methods

    /// <summary>
    /// Returns the type name only, so that no secret reaches a log.
    /// </summary>
    public override string ToString() => nameof(SavedSession);

    #endregion
}
