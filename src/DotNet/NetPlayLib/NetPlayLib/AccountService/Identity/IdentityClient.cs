using NetPlayLib.AccountService.Session;

namespace NetPlayLib.AccountService.Identity;

/// <summary>
/// The sign-in methods of the account. Get it from <see cref="User.Identities"/>.
/// </summary>
public sealed partial class IdentityClient
{
    #region Fields

    private const string Path = "api/v1/auth/identities";
    private readonly AccountSession session;

    #endregion

    #region Constructors

    internal IdentityClient(AccountSession session) => this.session = session;

    #endregion

    #region Identities

    /// <inheritdoc cref="GetAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public IdentityInfo Get() =>
        Task.Run(() => GetAsync()).GetAwaiter().GetResult();

    /// <summary>
    /// Reads which sign-in methods the account has.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="AccountException">The server rejected the request, or sign-in is required again (<c>INVALID_TOKEN</c>). Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="System.Text.Json.JsonException">The response could not be read.</exception>
    public async Task<IdentityInfo> GetAsync(CancellationToken cancellationToken = default)
    {
        var response = await session.SendAsync(HttpMethod.Get, Path, null, cancellationToken)
            .ConfigureAwait(false);
        return AccountClient.Read<IdentityInfo>(response);
    }

    /// <inheritdoc cref="LinkAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Link(string provider, string token, string? currentPassword = null) =>
        Task.Run(() => LinkAsync(provider, token, currentPassword)).GetAwaiter().GetResult();

    /// <summary>
    /// Links a social sign-in provider to the account. A guest becomes a regular account.
    /// </summary>
    /// <param name="provider">The social sign-in provider.</param>
    /// <param name="token">The token from the provider's SDK.</param>
    /// <param name="currentPassword">The account password, when the server asks for it.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="AccountException">The server rejected the request, or sign-in is required again (<c>INVALID_TOKEN</c>). Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="System.Text.Json.JsonException">The response could not be read.</exception>
    public Task LinkAsync(string provider, string token, string? currentPassword = null,
        CancellationToken cancellationToken = default)
    {
        object body = currentPassword is null ? new { provider, token } : new { provider, token, currentPassword };
        return session.LinkIdentityAsync(Path, body, cancellationToken);
    }

    /// <inheritdoc cref="UnlinkAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Unlink(string provider, string? currentPassword = null) =>
        Task.Run(() => UnlinkAsync(provider, currentPassword)).GetAwaiter().GetResult();

    /// <summary>
    /// Removes a social sign-in provider from the account.
    /// </summary>
    /// <param name="provider">The social sign-in provider.</param>
    /// <param name="currentPassword">The account password, when the server asks for it.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="AccountException">The server rejected the request, or sign-in is required again (<c>INVALID_TOKEN</c>). Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="System.Text.Json.JsonException">The response could not be read.</exception>
    public Task UnlinkAsync(string provider, string? currentPassword = null,
        CancellationToken cancellationToken = default)
    {
        object body = currentPassword is null ? new { provider } : new { provider, currentPassword };
        return session.SendAsync(HttpMethod.Delete, Path, body, cancellationToken);
    }

    #endregion
}
