namespace NetPlayLib.AccountService.Session;

/// <summary>A saved account session that can be passed back to the library without handling its tokens.</summary>
public sealed partial class SavedSession
{
    #region Fields

    private readonly SessionData data;

    public Uri AccountServiceUrl => data.AccountServiceUrl;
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

    /// <summary>Reads the stored session, or returns null when nothing is stored.</summary>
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

    public override string ToString() => nameof(SavedSession);

    #endregion
}
