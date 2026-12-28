using NetPlayLib;
using NetPlayLib.AccountService;
using NetPlayLib.AccountService.Profile;

namespace ExampleChat;

public sealed partial class ClientState
{
    #region Fields

    private bool signingIn;

    public User? User { get; private set; }
    public ProfileData? Profile { get; private set; }

    public User SignedIn => User ?? throw new InvalidOperationException("Chưa đăng nhập.");

    /// <summary>The saved session of the current profile.</summary>
    public NetPlayLib.AccountService.Session.ISessionStore SessionStore => store!;

    #endregion

    #region Sign-in

    public AccountClient Account() => new(new Uri(Settings.AccountUrl), store!);

    /// <summary>Signs in, then connects matchmaking so the lobby is ready.</summary>
    public async Task SignInAsync(Func<Task<User>> signIn)
    {
        if (signingIn)
            return;
        signingIn = true;
        await RunAsync(async () =>
        {
            if (User is not null)
                throw new InvalidOperationException("Đăng xuất trước đã.");
            await DisconnectAsync();
            User = await signIn();
            ShowProfile(await User.Profile.GetAsync());
            Log($"Đã đăng nhập: {Profile!.DisplayName} ({Profile.Id}).");
            Notify();
            await ConnectAsync();
        });
        signingIn = false;
    }

    public void ShowProfile(ProfileData profile)
    {
        Profile = profile;
        Notify();
    }

    public async Task LogoutAsync()
    {
        var leaving = SignedIn;
        await RoomView.LeaveAsync();
        await DisconnectAsync();
        try
        {
            await leaving.LogoutAsync();
        }
        finally
        {
            ForgetUser();
        }

        Log("Đã đăng xuất.");
    }

    public void ForgetUser()
    {
        User = null;
        Profile = null;
        Overlay = Overlay.None;
        RoomView.ForgetSeat();
    }

    #endregion
}
