using NetPlayLib.AccountService;
using NetPlayLib.AccountService.Bans;
using NetPlayLib.AccountService.GameData;
using NetPlayLib.AccountService.Games;
using NetPlayLib.AccountService.Profile;
using NetPlayLib.AccountService.Identity;
using NetPlayLib.AccountService.Password;
using NetPlayLib.AccountService.Session;
using NetPlayLib.GameMatchMaking;

namespace NetPlayLib;

/// <summary>
/// A signed-in account. Account calls made through it refresh the access token when needed; a session store, when given, is updated at the same time.
/// </summary>
public sealed partial class User
{
    #region Fields

    private readonly AccountSession session;

    /// <summary>
    /// The Account Service of this session.
    /// </summary>
    public Uri AccountServiceUrl => session.AccountServiceUrl;
    /// <summary>
    /// Whether this is a guest account.
    /// </summary>
    public bool IsGuest => session.IsGuest;
    /// <summary>
    /// Whether the session is still usable. Check it after an <c>INVALID_TOKEN</c> error.
    /// </summary>
    public AccountSessionStatus SessionStatus => session.Status;

    /// <summary>
    /// A snapshot of the current session, usable to sign back in.
    /// </summary>
    public SavedSession SavedSession => session.Saved;

    /// <summary>
    /// The profile.
    /// </summary>
    public ProfileClient Profile { get; }
    /// <summary>
    /// Saved data per game.
    /// </summary>
    public GameDataClient GameData { get; }
    /// <summary>
    /// Sign-in sessions.
    /// </summary>
    public SessionClient Sessions { get; }
    /// <summary>
    /// Linked sign-in methods.
    /// </summary>
    public IdentityClient Identities { get; }
    /// <summary>
    /// Password management.
    /// </summary>
    public PasswordClient Password { get; }
    /// <summary>
    /// Game catalog and play history.
    /// </summary>
    public GamesClient Games { get; }
    /// <summary>
    /// Bans.
    /// </summary>
    public BanClient Bans { get; }

    #endregion

    #region Constructors

    internal User(AccountSession session)
    {
        this.session = session;
        Profile = new ProfileClient(session);
        GameData = new GameDataClient(session);
        Sessions = new SessionClient(session);
        Identities = new IdentityClient(session);
        Password = new PasswordClient(session);
        Games = new GamesClient(session);
        Bans = new BanClient(session);
    }

    #endregion

    #region Matchmaking

    /// <inheritdoc cref="ConnectMatchmakingAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public MatchmakingClient ConnectMatchmaking(MatchmakingOptions options) =>
        Task.Run(() => ConnectMatchmakingAsync(options)).GetAwaiter().GetResult();

    /// <summary>
    /// Connects to Matchmaking as this account.
    /// </summary>
    /// <param name="options">Connection settings.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>A connected client. Dispose it when done.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="options"/> is null.</exception>
    /// <exception cref="AccountException">The access token could not be refreshed, for example <c>INVALID_TOKEN</c> when sign-in is required again.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The Account Service could not be reached while refreshing the token.</exception>
    /// <exception cref="Newtonsoft.Json.JsonException">The Account Service response could not be read.</exception>
    /// <exception cref="MatchmakingException">The server refused the sign-in. Match on <see cref="MatchmakingException.ErrorCode"/>.</exception>
    /// <exception cref="System.ArgumentException">The endpoint in the options is not an absolute ws or wss URL.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException">A limit in the options is invalid.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The server could not be reached.</exception>
    /// <exception cref="System.TimeoutException">The sign-in got no response within <see cref="MatchmakingOptions.RequestTimeout"/>.</exception>
    /// <exception cref="System.IO.IOException">The server closed the connection.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server does not speak the expected protocol.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>.</exception>
    public async Task<MatchmakingClient> ConnectMatchmakingAsync(MatchmakingOptions options,
        CancellationToken cancellationToken = default)
    {
        if (options is null)
            throw new ArgumentNullException(nameof(options));
        var data = await session.EnsureAccessTokenAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            return await ConnectAsync(data).ConfigureAwait(false);
        }
        catch (MatchmakingException error) when (error.ErrorCode == "INVALID_TOKEN")
        {
            data = await session.EnsureAccessTokenAsync(data.AccessToken, cancellationToken).ConfigureAwait(false);
            return await ConnectAsync(data).ConfigureAwait(false);
        }

        Task<MatchmakingClient> ConnectAsync(SessionData credentials) => MatchmakingClient.ConnectAsync(options,
            credentials.AccessToken ?? throw new InvalidOperationException("An account access token is required."),
            cancellationToken);
    }

    #endregion

    #region Account

    /// <inheritdoc cref="LogoutAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void Logout() =>
        Task.Run(() => LogoutAsync()).GetAwaiter().GetResult();

    /// <summary>
    /// Signs out. The local credentials are removed even when the server cannot be reached.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="AccountException">The server rejected the request, or sign-in is required again (<c>INVALID_TOKEN</c>). Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="Newtonsoft.Json.JsonException">The response could not be read.</exception>
    public Task LogoutAsync(CancellationToken cancellationToken = default) =>
        session.LogoutAsync(cancellationToken);

    /// <inheritdoc cref="UpgradeGuestAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void UpgradeGuest(string newPassword, string? userName = null) =>
        Task.Run(() => UpgradeGuestAsync(newPassword, userName)).GetAwaiter().GetResult();

    /// <summary>
    /// Turns a guest account into a regular account with a password.
    /// </summary>
    /// <param name="newPassword">The new password.</param>
    /// <param name="userName">The sign-in name, or null to leave it to the server.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="System.InvalidOperationException">The account is not a guest account.</exception>
    /// <exception cref="AccountException">The server rejected the request, or sign-in is required again (<c>INVALID_TOKEN</c>). Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="Newtonsoft.Json.JsonException">The response could not be read.</exception>
    public Task UpgradeGuestAsync(string newPassword, string? userName = null,
        CancellationToken cancellationToken = default) =>
        session.SetPasswordAsync(newPassword, userName, guestOnly: true, cancellationToken);

    /// <inheritdoc cref="RequestDeletionAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public AccountDeletionResult RequestDeletion(string? currentPassword = null, string? provider = null,
        string? token = null, string? authorizationCode = null) =>
        Task.Run(() => RequestDeletionAsync(currentPassword, provider, token, authorizationCode)).GetAwaiter().GetResult();

    /// <summary>
    /// Requests deletion of the account and signs out. A guest can use the saved guest credential.
    /// </summary>
    /// <param name="currentPassword">Proof for an account with a password.</param>
    /// <param name="provider">Proof for a social account: the provider name.</param>
    /// <param name="token">Proof for a social account: a fresh token from the provider.</param>
    /// <param name="authorizationCode">Apple authorization code, to revoke Sign in with Apple.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>When the account was archived and may be deleted.</returns>
    /// <exception cref="AccountException">The server rejected the request, or sign-in is required again (<c>INVALID_TOKEN</c>). Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="Newtonsoft.Json.JsonException">The response could not be read.</exception>
    public Task<AccountDeletionResult> RequestDeletionAsync(string? currentPassword = null,
        string? provider = null, string? token = null, string? authorizationCode = null,
        CancellationToken cancellationToken = default) =>
        session.RequestDeletionAsync(currentPassword, provider, token, authorizationCode, cancellationToken);

    #endregion
}

