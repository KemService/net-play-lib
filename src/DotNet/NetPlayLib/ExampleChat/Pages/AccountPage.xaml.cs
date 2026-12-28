using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using NetPlayLib;
using NetPlayLib.AccountService;
using NetPlayLib.AccountService.GameData;
using NetPlayLib.AccountService.Profile;

namespace ExampleChat.Pages;

/// <summary>The account pages: profile, security, sessions and game data. The menu picks the one shown.</summary>
public partial class AccountPage : UserControl, IPage
{
    #region Fields

    private readonly ClientState state;
    private long? gameDataVersion;
    private AppPage shown;

    private User User => state.SignedIn;

    private string GameCode =>
        GameBox.SelectedValue as string ?? throw new InvalidOperationException("Chọn một game.");

    #endregion

    #region Constructors

    public AccountPage(ClientState state)
    {
        InitializeComponent();
        this.state = state;
        Unloaded += (_, _) => ClearSecrets();
    }

    #endregion

    #region View

    public void Refresh()
    {
        if (shown != state.Page)
        {
            ClearSecrets();
            Scroller.ScrollToTop();
        }

        shown = state.Page;

        TitleText.Text = shown switch
        {
            AppPage.Security => "Bảo mật",
            AppPage.Sessions => "Phiên đăng nhập",
            AppPage.GameData => "Game data",
            _ => "Hồ sơ"
        };
        Ui.Show(ProfilePanel, shown == AppPage.Profile);
        Ui.Show(SecurityPanel, shown == AppPage.Security);
        Ui.Show(SessionsPanel, shown == AppPage.Sessions);
        Ui.Show(DataPanel, shown == AppPage.GameData);
        Ui.Show(UpgradePanel, state.User?.IsGuest == true);
    }

    private void ClearSecrets()
    {
        ProfilePasswordInput.Clear();
        CurrentPasswordInput.Clear();
        NewPasswordInput.Clear();
        TokenInput.Clear();
        VerifyCodeBox.Clear();
        AuthorizationCodeBox.Clear();
    }

    /// <summary>Called each time the page is opened; nothing from the previous visit stays.</summary>
    public async void Load()
    {
        ClearSecrets();
        SessionList.Items.Clear();
        PlayedList.Items.Clear();
        BanList.Items.Clear();
        ForgetGameData();
        ShowAvatar();

        await state.RunAsync(async () =>
        {
            ShowProfile(await User.Profile.GetAsync());

            foreach (var game in await User.Games.ListPlayedAsync())
                PlayedList.Items.Add($"{game.Name}{(game.Active ? "" : " (đã tắt)")} · " +
                                     $"lưu lần cuối {game.LastSavedAt.LocalDateTime}");

            var bans = await User.Bans.ListAsync();
            if (bans.Account is { } account)
                BanList.Items.Add($"Tài khoản: {account.Reason} · {Until(account.ExpiresAt)}");
            foreach (var ban in bans.Games)
                BanList.Items.Add($"{ban.Name}: {ban.Reason} · {Until(ban.ExpiresAt)}");

            GameBox.ItemsSource = await User.Games.ListAsync();
            GameBox.SelectedValue = state.Settings.GameCode;

            await ReloadSessionsAsync();
        });
    }

    private static string Until(DateTimeOffset? time) =>
        time is { } until ? $"đến {until.LocalDateTime}" : "vĩnh viễn";

    private void ShowProfile(ProfileData profile)
    {
        state.ShowProfile(profile);
        ShowAvatar();
        NameBox.Text = profile.DisplayName;
        EmailBox.Text = profile.Email;
        ProfileText.Text = $"username {profile.Username} · email {(profile.EmailVerified ? "đã" : "chưa")} xác minh" +
                           $" · tạo lúc {profile.CreatedAt.LocalDateTime}";
    }

    #endregion

    #region Avatar

    private void ShowAvatar()
    {
        var avatar = new PeerAvatar(state.PlayerName);
        avatar.SetPicture(AvatarImage.ReadStored(state.Avatar));
        AvatarView.Content = avatar;
        Ui.Show(RemoveAvatarButton, state.Avatar is not null);
    }

    private async void ChooseAvatar(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Title = "Chọn avatar", Filter = "Ảnh JPEG, PNG|*.jpg;*.jpeg;*.png" };
        if (dialog.ShowDialog(Window.GetWindow(this)) != true)
            return;
        await state.RunAsync(async () =>
        {
            if (new FileInfo(dialog.FileName).Length > AvatarImage.MaxUploadBytes)
                throw new InvalidOperationException("Ảnh lớn hơn 2 MB.");
            await state.SetAvatarAsync(await File.ReadAllBytesAsync(dialog.FileName));
            ShowAvatar();
            state.Alert("Đã đổi avatar.");
        });
    }

    private async void RemoveAvatar(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        await state.RemoveAvatarAsync();
        ShowAvatar();
        state.Alert("Đã gỡ avatar.");
    });

    #endregion

    #region Profile

    private async void UpdateProfile(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        ShowProfile(await User.Profile.UpdateAsync(
            new ProfileUpdate(Ui.Optional(NameBox), Ui.Optional(EmailBox)), Ui.Optional(ProfilePasswordInput)));
        state.Alert("Đã cập nhật hồ sơ.");
    });

    private async void RequestEmailVerification(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        await User.Profile.RequestEmailVerificationAsync(Ui.Optional(ProfilePasswordInput));
        state.Alert("Đã gửi mã xác minh.");
    });

    private async void VerifyEmail(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        await User.Profile.VerifyEmailAsync(VerifyCodeBox.Text.Trim());
        ShowProfile(await User.Profile.GetAsync());
        state.Alert("Đã xác minh email.");
    });

    #endregion

    #region Password

    // A guest that gets a password or a social login can no longer use its guest token.
    private async Task LeaveGuestAsync(Func<Task> change)
    {
        var guest = User.IsGuest;
        await change();
        if (guest)
            state.Profiles.ForgetGuest();
    }

    private async void ChangePassword(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        await User.Password.ChangeAsync(CurrentPasswordInput.Password, NewPasswordInput.Password);
        state.Alert("Đã đổi mật khẩu.");
    });

    private async void SetPassword(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        await LeaveGuestAsync(() => User.Password.SetAsync(NewPasswordInput.Password));
        state.Alert("Đã đặt mật khẩu.");
    });

    private async void UpgradeGuest(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        await LeaveGuestAsync(() => User.UpgradeGuestAsync(NewPasswordInput.Password, Ui.Optional(UpgradeNameBox)));
        ShowProfile(await User.Profile.GetAsync());
        state.Alert("Đã nâng cấp guest.");
    });

    #endregion

    #region Sessions

    private async void ListSessions(object sender, RoutedEventArgs e) => await state.RunAsync(ReloadSessionsAsync);

    private async Task ReloadSessionsAsync()
    {
        var sessions = await User.Sessions.ListAsync();
        Ui.Fill(SessionList, sessions.Select(session => ((object)session.Id,
            $"{(session.Current ? "★ " : "")}{session.UserAgent} · {session.Ip} · " +
            $"dùng lần cuối {session.LastUsedAt.LocalDateTime}")));
    }

    private async void RevokeSession(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        await User.Sessions.RevokeAsync(Ui.Selected<Guid>(SessionList, "Chọn một phiên."));
        state.Alert("Đã thu hồi phiên.");
        // Revoking the current session signs this window out; RunAsync handles that.
        if (User.SessionStatus == AccountSessionStatus.SignedIn)
            await ReloadSessionsAsync();
    });

    private async void RevokeOtherSessions(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        await User.Sessions.RevokeOthersAsync();
        await ReloadSessionsAsync();
        state.Alert("Đã thu hồi các phiên khác.");
    });

    #endregion

    #region Identities

    private async void LoadIdentities(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        var identities = await User.Identities.GetAsync();
        state.Alert($"Có mật khẩu: {identities.HasPassword}, social: [{string.Join(", ", identities.Providers)}], " +
                  $"guest: {identities.IsGuest}.");
    });

    private async void LinkIdentity(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        await LeaveGuestAsync(() => User.Identities.LinkAsync(ProviderBox.Text.Trim(), TokenInput.Password,
            Ui.Optional(CurrentPasswordInput)));
        state.Alert("Đã liên kết.");
    });

    private async void UnlinkIdentity(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        await User.Identities.UnlinkAsync(ProviderBox.Text.Trim(), Ui.Optional(CurrentPasswordInput));
        state.Alert("Đã gỡ liên kết.");
    });

    #endregion

    #region Game data

    private void GameChanged(object sender, SelectionChangedEventArgs e) => ForgetGameData();

    private void ForgetGameData()
    {
        gameDataVersion = null;
        DataBox.Clear();
        VersionText.Text = "Chưa đọc.";
    }

    private async void LoadGameData(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        ShowGameData(await User.GameData.GetAsync(GameCode));
        state.Log("Đã đọc game data.");
    });

    private async void SaveGameData(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        var version = gameDataVersion ?? throw new InvalidOperationException("Đọc game data trước khi lưu.");
        var data = Ui.Json(DataBox) ?? throw new InvalidOperationException("Nhập một object JSON.");
        try
        {
            ShowGameData(await User.GameData.SaveAsync(GameCode, data, version));
            state.Alert("Đã lưu game data.");
        }
        catch (GameDataConflictException conflict)
        {
            ShowGameData(conflict.Current);
            state.Alert("Xung đột: đang hiện bản mới nhất trên server, sửa lại rồi lưu.");
        }
    });

    private void ShowGameData(GameDataSnapshot snapshot)
    {
        gameDataVersion = snapshot.Version;
        VersionText.Text = $"Phiên bản {snapshot.Version}";
        DataBox.Text = JsonSerializer.Serialize(snapshot.UserData,
            new JsonSerializerOptions { WriteIndented = true });
    }

    #endregion

    #region Deletion

    private async void RequestDeletion(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        var current = User;
        if (Dialog.Ask(Window.GetWindow(this)!, "Xoá tài khoản",
                "Yêu cầu xoá tài khoản đang đăng nhập trong cửa sổ này?", "Không", "Xoá tài khoản") != 1)
            return;
        var token = Ui.Optional(TokenInput);
        var guest = current.IsGuest;
        var result = await current.RequestDeletionAsync(Ui.Optional(CurrentPasswordInput),
            token is null ? null : Ui.Optional(ProviderBox), token, Ui.Optional(AuthorizationCodeBox));
        if (guest)
            state.Profiles.ForgetGuest();
        await state.RoomView.LeaveAsync();
        await state.DisconnectAsync();
        state.ForgetUser();
        state.Alert($"Tài khoản sẽ bị xoá sau {result.DeletableAt.LocalDateTime}.");
    });

    #endregion
}
