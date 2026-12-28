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

public sealed partial class User
{
    #region Fields

    private readonly AccountSession session;

    public Uri AccountServiceUrl => session.AccountServiceUrl;
    public bool IsGuest => session.IsGuest;
    public AccountSessionStatus SessionStatus => session.Status;

    /// <summary>A snapshot of the current session, usable to sign back in.</summary>
    public SavedSession SavedSession => session.Saved;

    public ProfileClient Profile { get; }
    public GameDataClient GameData { get; }
    public SessionClient Sessions { get; }
    public IdentityClient Identities { get; }
    public PasswordClient Password { get; }
    public GamesClient Games { get; }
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

    public Task LogoutAsync(CancellationToken cancellationToken = default) =>
        session.LogoutAsync(cancellationToken);

    /// <inheritdoc cref="UpgradeGuestAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void UpgradeGuest(string newPassword, string? userName = null) =>
        Task.Run(() => UpgradeGuestAsync(newPassword, userName)).GetAwaiter().GetResult();

    public Task UpgradeGuestAsync(string newPassword, string? userName = null,
        CancellationToken cancellationToken = default) =>
        session.SetPasswordAsync(newPassword, userName, guestOnly: true, cancellationToken);

    /// <inheritdoc cref="RequestDeletionAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public AccountDeletionResult RequestDeletion(string? currentPassword = null, string? provider = null,
        string? token = null, string? authorizationCode = null) =>
        Task.Run(() => RequestDeletionAsync(currentPassword, provider, token, authorizationCode)).GetAwaiter().GetResult();

    /// <summary>Requests deletion and signs out. A guest can use the saved guest credential.</summary>
    public Task<AccountDeletionResult> RequestDeletionAsync(string? currentPassword = null,
        string? provider = null, string? token = null, string? authorizationCode = null,
        CancellationToken cancellationToken = default) =>
        session.RequestDeletionAsync(currentPassword, provider, token, authorizationCode, cancellationToken);

    #endregion
}

