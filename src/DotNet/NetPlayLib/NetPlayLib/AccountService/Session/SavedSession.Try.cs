namespace NetPlayLib.AccountService.Session;

public partial class SavedSession
{
    #region Loading

    /// <inheritdoc cref="TryLoadAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public static NetPlayResult<SavedSession?> TryLoad(ISessionStore sessionStore) =>
        Task.Run(() => TryLoadAsync(sessionStore)).GetAwaiter().GetResult();

    /// <summary><see cref="LoadAsync"/> that reports a failure in the result instead of throwing.</summary>
    public static Task<NetPlayResult<SavedSession?>> TryLoadAsync(ISessionStore sessionStore,
        CancellationToken cancellationToken = default) =>
        NetPlayResult.RunAsync(() => LoadAsync(sessionStore, cancellationToken));

    #endregion
}
