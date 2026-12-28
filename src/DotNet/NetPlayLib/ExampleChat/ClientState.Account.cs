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

    /// <summary>The JPEG of the signed-in player, or <c>null</c>. Read again only after it changes.</summary>
    public byte[]? Avatar { get; private set; }

    public User SignedIn => User ?? throw new InvalidOperationException("Chưa đăng nhập.");

    /// <summary>The saved session of the current profile.</summary>
    public NetPlayLib.AccountService.Session.ISessionStore SessionStore => store!;

    internal FileSessionStore Profiles => store!;

    /// <summary>The name typed for a Direct room by a player who is not signed in.</summary>
    public string TypedName { get; set; } = "";

    /// <summary>What other players see: the display name, else the username.</summary>
    public string PlayerName => Profile switch
    {
        null => TypedName.Trim(),
        { DisplayName.Length: > 0 } profile => profile.DisplayName,
        { } profile => profile.Username ?? ""
    };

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
            // Playing does not depend on the picture.
            var avatar = await User.Profile.TryGetAvatarAsync();
            Avatar = avatar.Value;
            if (!avatar.Success)
                Log($"Không tải được avatar. {Ui.Describe(avatar.Exception!)}");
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

    /// <summary>Uploads the picture and keeps the copy the server made of it.</summary>
    public async Task SetAvatarAsync(byte[] image)
    {
        await SignedIn.Profile.SetAvatarAsync(image);
        Avatar = await SignedIn.Profile.GetAvatarAsync();
    }

    public async Task RemoveAvatarAsync()
    {
        await SignedIn.Profile.RemoveAvatarAsync();
        Avatar = null;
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
        Avatar = null;
        Page = AppPage.SignIn;
        RoomView.ForgetSeat();
    }

    #endregion
}
