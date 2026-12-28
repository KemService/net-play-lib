namespace NetPlayLib.AccountService.Session;

/// <summary>
/// The account's sign-in sessions. Get it from <see cref="User.Sessions"/>.
/// </summary>
public sealed partial class SessionClient
{
    #region Fields

    internal const string Path = "api/v1/auth/sessions";
    private readonly AccountSession session;

    #endregion

    #region Constructors

    internal SessionClient(AccountSession session) => this.session = session;

    #endregion

    #region Sessions

    /// <inheritdoc cref="ListAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public IReadOnlyList<SessionInfo> List() =>
        Task.Run(() => ListAsync()).GetAwaiter().GetResult();

    /// <summary>
    /// Lists the active sessions.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="AccountException">The server rejected the request, or sign-in is required again (<c>INVALID_TOKEN</c>). Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="System.Text.Json.JsonException">The response could not be read.</exception>
    public async Task<IReadOnlyList<SessionInfo>> ListAsync(CancellationToken cancellationToken = default)
    {
        var response = await session.SendAsync(HttpMethod.Get, Path, null, cancellationToken)
            .ConfigureAwait(false);
        return AccountClient.Read<SessionInfo[]>(response);
    }

    /// <inheritdoc cref="RevokeAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Revoke(Guid sessionId) =>
        Task.Run(() => RevokeAsync(sessionId)).GetAwaiter().GetResult();

    /// <summary>
    /// Ends one session. Ending the current one signs this <see cref="User"/> out.
    /// </summary>
    /// <param name="sessionId">The session to end.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="AccountException">The server rejected the request, or sign-in is required again (<c>INVALID_TOKEN</c>). Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="System.Text.Json.JsonException">The response could not be read.</exception>
    public Task RevokeAsync(Guid sessionId, CancellationToken cancellationToken = default) =>
        session.RevokeAsync(sessionId, cancellationToken);

    /// <inheritdoc cref="RevokeOthersAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void RevokeOthers() =>
        Task.Run(() => RevokeOthersAsync()).GetAwaiter().GetResult();

    /// <summary>
    /// Ends every session except the current one.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="AccountException">The server rejected the request, or sign-in is required again (<c>INVALID_TOKEN</c>). Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="System.Text.Json.JsonException">The response could not be read.</exception>
    public Task RevokeOthersAsync(CancellationToken cancellationToken = default) =>
        session.SendAsync(HttpMethod.Delete, Path, null, cancellationToken);

    #endregion
}
