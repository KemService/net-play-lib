using NetPlayLib.AccountService;
using NetPlayLib.AccountService.GameData;
using NetPlayLib.AccountService.Profile;
using AccountSession = NetPlayLib.AccountService.Session.Session;

namespace NetPlayLib;

public sealed class User
{
    private readonly AccountSession session;

    internal User(AccountSession session)
    {
        this.session = session;
        Profile = new ProfileClient(session);
        GameData = new GameDataClient(session);
    }

    public Uri AccountServiceUrl => session.AccountServiceUrl;
    public bool IsGuest => session.IsGuest;
    public SessionStatus SessionStatus => session.Status;
    public ProfileClient Profile { get; }
    public GameDataClient GameData { get; }

    public Task LogoutAsync(CancellationToken cancellationToken = default) =>
        session.LogoutAsync(cancellationToken);

    public Task UpgradeGuestAsync(string newPassword, string? userName = null,
        CancellationToken cancellationToken = default) =>
        session.UpgradeGuestAsync(newPassword, userName, cancellationToken);
}

