namespace NetPlayLib.AccountService.Session;

/// <summary>A saved account session that can be passed back to the library without handling its tokens.</summary>
public sealed class SavedSession
{
    private readonly SessionData data;

    internal SavedSession(SessionData data) => this.data = data;

    public Uri AccountServiceUrl => data.AccountServiceUrl;
    public bool IsGuest => data.GuestToken is not null;
    internal string? GuestToken => data.GuestToken;

    /// <inheritdoc cref="LoadAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public static SavedSession? Load(ISessionStore sessionStore) =>
        Task.Run(() => LoadAsync(sessionStore)).GetAwaiter().GetResult();

    /// <summary>Reads the stored session, or returns null when nothing is stored.</summary>
    public static async Task<SavedSession?> LoadAsync(ISessionStore sessionStore,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sessionStore);
        var data = await sessionStore.LoadAsync(cancellationToken).ConfigureAwait(false);
        return data is null ? null : new SavedSession(data);
    }

    public override string ToString() => nameof(SavedSession);
}
