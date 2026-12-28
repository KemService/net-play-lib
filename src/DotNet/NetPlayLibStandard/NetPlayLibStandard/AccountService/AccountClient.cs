using System.Net.Http.Headers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NetPlayLib.AccountService.Session;
using NetPlayLib.Utils;

namespace NetPlayLib.AccountService;

/// <summary>
/// Entry point of the Account Service: sign-in, registration, password reset and session restore. Signing in returns a <see cref="User"/>.
/// </summary>
public sealed partial class AccountClient
{
    #region Fields

    private static readonly HttpClient DefaultHttpClient = new(new HttpClientHandler { AllowAutoRedirect = false });

    private readonly HttpClient httpClient;
    private readonly ISessionStore? sessionStore;

    /// <summary>
    /// The Account Service base URL, ending with a slash.
    /// </summary>
    public Uri AccountServiceUrl { get; }

    #endregion

    #region Constructors

    /// <summary>
    /// Creates a client for one Account Service.
    /// </summary>
    /// <param name="accountServiceUrl">Absolute http or https base URL, without user info, query or fragment.</param>
    /// <param name="sessionStore">Where the session is saved. Without it the session lasts only as long as the <see cref="User"/> object.</param>
    /// <param name="httpClient">Your own HTTP client. By default a shared client that does not follow redirects is used.</param>
    /// <exception cref="System.ArgumentNullException"><paramref name="accountServiceUrl"/> is null.</exception>
    /// <exception cref="System.ArgumentException">The URL is not an acceptable base URL.</exception>
    public AccountClient(Uri accountServiceUrl, ISessionStore? sessionStore = null, HttpClient? httpClient = null)
    {
        if (accountServiceUrl is null)
            throw new ArgumentNullException(nameof(accountServiceUrl));
        if (!accountServiceUrl.IsAbsoluteUri ||
            accountServiceUrl.Scheme is not ("https" or "http") ||
            accountServiceUrl.UserInfo.Length != 0 ||
            accountServiceUrl.Query.Length != 0 ||
            accountServiceUrl.Fragment.Length != 0)
        {
            throw new ArgumentException("An absolute HTTP or HTTPS base URL is required.", nameof(accountServiceUrl));
        }

        AccountServiceUrl = new Uri(accountServiceUrl.AbsoluteUri.TrimEnd('/') + "/");
        this.sessionStore = sessionStore;
        this.httpClient = httpClient ?? DefaultHttpClient;
    }

    /// <summary>
    /// Creates a client for the Account Service that a saved session belongs to.
    /// </summary>
    /// <param name="saved">A session loaded with <see cref="SavedSession.LoadAsync"/>.</param>
    /// <param name="sessionStore">Where the session is saved.</param>
    /// <param name="httpClient">Your own HTTP client.</param>
    /// <exception cref="System.ArgumentNullException"><paramref name="saved"/> is null.</exception>
    public AccountClient(SavedSession saved, ISessionStore? sessionStore = null, HttpClient? httpClient = null)
        : this((saved ?? throw new ArgumentNullException(nameof(saved))).AccountServiceUrl, sessionStore, httpClient)
    {
    }

    #endregion

    #region Sign in

    /// <inheritdoc cref="LoginAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public User Login(string userName, string password) =>
        Task.Run(() => LoginAsync(userName, password)).GetAwaiter().GetResult();

    /// <summary>
    /// Signs in with a user name and password.
    /// </summary>
    /// <remarks>An exception thrown by the session store is passed to the caller.</remarks>
    /// <param name="userName">The sign-in name.</param>
    /// <param name="password">The password.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The signed-in user.</returns>
    /// <exception cref="AccountException">The server rejected the request. Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="Newtonsoft.Json.JsonException">The response could not be read.</exception>
    public Task<User> LoginAsync(string userName, string password, CancellationToken cancellationToken = default) =>
        SignInAsync("api/v1/auth/login", new { username = userName, password }, cancellationToken);

    /// <inheritdoc cref="RegisterAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public User Register(string userName, string password, string? displayName = null,
        string? email = null) =>
        Task.Run(() => RegisterAsync(userName, password, displayName, email)).GetAwaiter().GetResult();

    /// <summary>
    /// Creates an account and signs in to it.
    /// </summary>
    /// <remarks>An exception thrown by the session store is passed to the caller.</remarks>
    /// <param name="userName">The sign-in name.</param>
    /// <param name="password">The password.</param>
    /// <param name="displayName">The name shown to players.</param>
    /// <param name="email">The email address.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The signed-in user.</returns>
    /// <exception cref="AccountException">The server rejected the request. Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="Newtonsoft.Json.JsonException">The response could not be read.</exception>
    public Task<User> RegisterAsync(string userName, string password, string? displayName = null,
        string? email = null, CancellationToken cancellationToken = default) =>
        SignInAsync("api/v1/auth/register", new { username = userName, password, displayName, email },
            cancellationToken);

    /// <inheritdoc cref="RegisterGuestAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public User RegisterGuest(string? displayName = null) =>
        Task.Run(() => RegisterGuestAsync(displayName)).GetAwaiter().GetResult();

    /// <summary>
    /// Creates a new guest account. Use a session store to sign back in to it later.
    /// </summary>
    /// <remarks>An exception thrown by the session store is passed to the caller.</remarks>
    /// <param name="displayName">The name shown to players.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The signed-in guest.</returns>
    /// <exception cref="AccountException">The server rejected the request. Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="Newtonsoft.Json.JsonException">The response could not be read.</exception>
    public async Task<User> RegisterGuestAsync(string? displayName = null,
        CancellationToken cancellationToken = default)
    {
        object body = displayName is null ? new { } : new { displayName };
        var response = await SendAsync(HttpMethod.Post, "api/v1/auth/guest", body, null, cancellationToken)
            .ConfigureAwait(false);
        var tokens = Read<TokenResponse>(response);
        if (string.IsNullOrEmpty(tokens.GuestToken))
            throw new JsonException("The guest sign-in response did not include a guest token.");

        return await OpenSessionAsync(tokens, tokens.GuestToken).ConfigureAwait(false);
    }

    /// <inheritdoc cref="LoginGuestAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public User LoginGuest(SavedSession saved) =>
        Task.Run(() => LoginGuestAsync(saved)).GetAwaiter().GetResult();

    /// <summary>
    /// Signs back in to the guest account of a saved session.
    /// </summary>
    /// <remarks>An exception thrown by the session store is passed to the caller.</remarks>
    /// <param name="saved">A saved session.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The signed-in guest.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="saved"/> is null.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="saved"/> is not a guest session, or belongs to another Account Service.</exception>
    /// <exception cref="AccountException">The server rejected the request. Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="Newtonsoft.Json.JsonException">The response could not be read.</exception>
    public async Task<User> LoginGuestAsync(SavedSession saved, CancellationToken cancellationToken = default)
    {
        if (saved is null)
            throw new ArgumentNullException(nameof(saved));
        if (string.IsNullOrWhiteSpace(saved.GuestToken))
            throw new ArgumentException("The saved session is not a guest session.", nameof(saved));
        // The guest token is a credential; never send it to a provider other than the one that issued it.
        if (saved.AccountServiceUrl.AbsoluteUri.TrimEnd('/') != AccountServiceUrl.AbsoluteUri.TrimEnd('/'))
            throw new ArgumentException("The saved session belongs to another Account Service.", nameof(saved));

        var response = await SendAsync(HttpMethod.Post, "api/v1/auth/guest", new { saved.GuestToken }, null,
            cancellationToken).ConfigureAwait(false);
        return await OpenSessionAsync(Read<TokenResponse>(response), saved.GuestToken).ConfigureAwait(false);
    }

    /// <inheritdoc cref="LoginSocialAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public (User User, bool Created) LoginSocial(string provider, string token, string? displayName = null) =>
        Task.Run(() => LoginSocialAsync(provider, token, displayName)).GetAwaiter().GetResult();

    /// <summary>
    /// Signs in with a token obtained from the selected provider's SDK.
    /// </summary>
    /// <remarks>An exception thrown by the session store is passed to the caller.</remarks>
    /// <param name="provider">The social sign-in provider.</param>
    /// <param name="token">The token from the provider's SDK.</param>
    /// <param name="displayName">The name shown to players.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The signed-in user, and whether this sign-in created the account.</returns>
    /// <exception cref="AccountException">The server rejected the request. Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="Newtonsoft.Json.JsonException">The response could not be read.</exception>
    public async Task<(User User, bool Created)> LoginSocialAsync(string provider, string token,
        string? displayName = null, CancellationToken cancellationToken = default)
    {
        object body = displayName is null ? new { provider, token } : new { provider, token, displayName };
        var response = await SendAsync(HttpMethod.Post, "api/v1/auth/social", body, null, cancellationToken)
            .ConfigureAwait(false);
        var created = (response as JObject)?["created"] is { Type: JTokenType.Boolean } flag
            ? (bool)flag
            : throw new JsonException("The social sign-in response has no created flag.");
        var user = await OpenSessionAsync(Read<TokenResponse>(response), null).ConfigureAwait(false);
        return (user, created);
    }

    #endregion

    #region Password reset

    /// <inheritdoc cref="RequestPasswordResetAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void RequestPasswordReset(string email) =>
        Task.Run(() => RequestPasswordResetAsync(email)).GetAwaiter().GetResult();

    /// <summary>
    /// Requests a reset code. Success does not indicate whether any email was sent.
    /// </summary>
    /// <param name="email">The email address.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="AccountException">The server rejected the request. Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="Newtonsoft.Json.JsonException">The response could not be read.</exception>
    public Task RequestPasswordResetAsync(string email, CancellationToken cancellationToken = default) =>
        SendAsync(HttpMethod.Post, "api/v1/auth/password/forgot", new { email }, null, cancellationToken);

    /// <inheritdoc cref="ResetPasswordAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void ResetPassword(string email, string code, string newPassword) =>
        Task.Run(() => ResetPasswordAsync(email, code, newPassword)).GetAwaiter().GetResult();

    /// <summary>
    /// Sets a new password using the emailed reset code.
    /// </summary>
    /// <param name="email">The email address.</param>
    /// <param name="code">The emailed code.</param>
    /// <param name="newPassword">The new password.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="AccountException">The server rejected the request. Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="Newtonsoft.Json.JsonException">The response could not be read.</exception>
    public Task ResetPasswordAsync(string email, string code, string newPassword,
        CancellationToken cancellationToken = default) =>
        SendAsync(HttpMethod.Post, "api/v1/auth/password/reset", new { email, code, newPassword }, null,
            cancellationToken);

    #endregion

    #region Health

    /// <inheritdoc cref="CheckHealthAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public string CheckHealth() =>
        Task.Run(() => CheckHealthAsync()).GetAwaiter().GetResult();

    /// <summary>
    /// Asks the Account Service whether it is running.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The status text of the service.</returns>
    /// <exception cref="AccountException">The server rejected the request. Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="Newtonsoft.Json.JsonException">The response could not be read.</exception>
    public async Task<string> CheckHealthAsync(CancellationToken cancellationToken = default)
    {
        var response = await SendAsync(HttpMethod.Get, "healthz", null, null, cancellationToken)
            .ConfigureAwait(false);
        return Read<HealthResponse>(response).Status;
    }

    #endregion

    #region Session restore

    /// <inheritdoc cref="ContinueSessionAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public static User? ContinueSession(ISessionStore sessionStore, HttpClient? httpClient = null) =>
        Task.Run(() => ContinueSessionAsync(sessionStore, httpClient: httpClient)).GetAwaiter().GetResult();

    /// <summary>
    /// Restores one saved session.
    /// </summary>
    /// <remarks>An exception thrown by the session store is passed to the caller.</remarks>
    /// <param name="sessionStore">Where the session is saved.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <param name="httpClient">Your own HTTP client.</param>
    /// <returns>The signed-in user, or null when nothing is saved or sign-in is required.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="sessionStore"/> is null.</exception>
    /// <exception cref="AccountException">The server rejected the request. Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="Newtonsoft.Json.JsonException">The response could not be read.</exception>
    public static async Task<User?> ContinueSessionAsync(ISessionStore sessionStore,
        CancellationToken cancellationToken = default, HttpClient? httpClient = null)
    {
        if (sessionStore is null)
            throw new ArgumentNullException(nameof(sessionStore));
        var data = await sessionStore.LoadAsync(cancellationToken).ConfigureAwait(false);
        if (data is null)
            return null;

        var client = new AccountClient(data.AccountServiceUrl, sessionStore, httpClient);
        var session = new AccountSession(client, sessionStore, data);
        try
        {
            await session.EnsureAccessTokenAsync(cancellationToken).ConfigureAwait(false);
            return new User(session);
        }
        catch (AccountException error) when (error.IsInvalidToken)
        {
            return null;
        }
    }

    #endregion

    #region HTTP

    private async Task<User> SignInAsync(string path, object body, CancellationToken cancellationToken)
    {
        var response = await SendAsync(HttpMethod.Post, path, body, null, cancellationToken).ConfigureAwait(false);
        return await OpenSessionAsync(Read<TokenResponse>(response), null).ConfigureAwait(false);
    }

    private async Task<User> OpenSessionAsync(TokenResponse tokens, string? guestToken)
    {
        var data = tokens.ToSessionData(AccountServiceUrl, guestToken);
        if (sessionStore is not null)
            await sessionStore.SaveAsync(data, CancellationToken.None).ConfigureAwait(false);

        return new User(new AccountSession(this, sessionStore, data));
    }

    internal async Task<JToken> SendAsync(HttpMethod method, string path, object? body,
        string? accessToken, CancellationToken cancellationToken)
    {
        using var request = CreateRequest(method, path, body, accessToken);
        using var response = await httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        return await ReadDataAsync(response).ConfigureAwait(false);
    }

    /// <summary>Reads a JPEG file. Only its errors use the JSON envelope.</summary>
    internal async Task<byte[]> GetImageAsync(string path, string? accessToken, CancellationToken cancellationToken)
    {
        using var request = CreateRequest(HttpMethod.Get, path, null, accessToken);
        using var response = await httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        // Throws for every failed status.
        if (!response.IsSuccessStatusCode)
            await ReadDataAsync(response).ConfigureAwait(false);

        var image = await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
        if (response.Content.Headers.ContentType?.MediaType != "image/jpeg" || image.Length == 0)
            throw new JsonException("The Account Service response is not a JPEG image.");
        return image;
    }

    /// <summary>Bytes are sent as an image file, any other body as JSON.</summary>
    private HttpRequestMessage CreateRequest(HttpMethod method, string path, object? body, string? accessToken)
    {
        var request = new HttpRequestMessage(method, new Uri(AccountServiceUrl, path));
        if (accessToken is not null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        if (body is byte[] image)
        {
            request.Content = new ByteArrayContent(image);
            var isPng = image.AsSpan().StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47 });
            request.Content.Headers.ContentType = new MediaTypeHeaderValue(isPng ? "image/png" : "image/jpeg");
        }
        else if (body is not null)
        {
            request.Content = new ByteArrayContent(StrictJson.Serialize(body));
            request.Content.Headers.ContentType =
                new MediaTypeHeaderValue("application/json") { CharSet = "utf-8" };
        }

        return request;
    }

    private static async Task<JToken> ReadDataAsync(HttpResponseMessage response)
    {
        Envelope? envelope;
        try
        {
            var content = await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
            envelope = StrictJson.Deserialize<Envelope>(StrictJson.Parse(content), true);
        }
        catch (JsonException) when (!response.IsSuccessStatusCode)
        {
            throw new AccountException(response.StatusCode, "HTTP_ERROR", null, null);
        }

        if (!response.IsSuccessStatusCode || envelope?.Success != true)
        {
            var code = string.IsNullOrEmpty(envelope?.ErrorCode) ? "HTTP_ERROR" : envelope.ErrorCode;
            throw new AccountException(response.StatusCode, code, envelope?.ErrorMessage, envelope?.Data);
        }

        return envelope.Data;
    }

    internal static T Read<T>(JToken value) where T : class =>
        StrictJson.Deserialize<T>(value, true) ?? throw new JsonException("The Account Service response has no data.");

    #endregion

    #region Nested types

    private sealed record HealthResponse(string Status);

    private sealed record Envelope(bool Success, string? ErrorCode, string? ErrorMessage, JToken Data);

    internal sealed record TokenResponse(string AccessToken, string RefreshToken, int ExpiresIn, string? GuestToken)
    {
        #region Methods

        internal SessionData ToSessionData(Uri url, string? guestToken)
        {
            if (string.IsNullOrWhiteSpace(AccessToken) || string.IsNullOrWhiteSpace(RefreshToken) || ExpiresIn <= 0)
                throw new JsonException("The Account Service response contains an invalid token pair.");

            return new SessionData(url, AccessToken, RefreshToken,
                DateTimeOffset.UtcNow.AddSeconds(ExpiresIn), guestToken);
        }

        public override string ToString() => nameof(TokenResponse);

        #endregion
    }

    #endregion
}

