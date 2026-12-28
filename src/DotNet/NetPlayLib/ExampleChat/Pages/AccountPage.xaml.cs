using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using NetPlayLib;
using NetPlayLib.AccountService;
using NetPlayLib.AccountService.GameData;
using NetPlayLib.AccountService.Profile;

namespace ExampleChat.Pages;

/// <summary>Profile, played games, bans and the rarely used account actions.</summary>
public partial class AccountPage : UserControl, IPage
{
    #region Fields

    private readonly ClientState state;
    private long? gameDataVersion;

    private User User => state.SignedIn;

    private string GameCode =>
        GameBox.SelectedValue as string ?? throw new InvalidOperationException("Chọn một game.");

    #endregion

    #region Constructors

    public AccountPage(ClientState state)
    {
        InitializeComponent();
        this.state = state;
    }

    #endregion

    #region View

    public void Refresh() => Ui.Show(UpgradePanel, state.User?.IsGuest == true);

    /// <summary>Called each time the page is opened; nothing from the previous visit stays.</summary>
    public async void Load()
    {
        CurrentPasswordInput.Clear();
        NewPasswordInput.Clear();
        TokenInput.Clear();
        VerifyCodeBox.Clear();
        AuthorizationCodeBox.Clear();
        SessionList.Items.Clear();
        PlayedList.Items.Clear();
        BanList.Items.Clear();
        ForgetGameData();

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
        });
    }

    private static string Until(DateTimeOffset? time) =>
        time is { } until ? $"đến {until.LocalDateTime}" : "vĩnh viễn";

    private void ShowProfile(ProfileData profile)
    {
        state.ShowProfile(profile);
        NameBox.Text = profile.DisplayName;
        EmailBox.Text = profile.Email;
        ProfileText.Text = $"username {profile.Username} · email {(profile.EmailVerified ? "đã" : "chưa")} xác minh" +
                           $" · tạo lúc {profile.CreatedAt.LocalDateTime}";
    }

    private void Back(object sender, RoutedEventArgs e) => state.Open(Overlay.None);

    #endregion

    #region Profile

    private async void UpdateProfile(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        ShowProfile(await User.Profile.UpdateAsync(
            new ProfileUpdate(Ui.Optional(NameBox), Ui.Optional(EmailBox)), Ui.Optional(CurrentPasswordInput)));
        state.Log("Đã cập nhật hồ sơ.");
    });

    private async void RequestEmailVerification(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        await User.Profile.RequestEmailVerificationAsync(Ui.Optional(CurrentPasswordInput));
        state.Log("Đã gửi mã xác minh.");
    });

    private async void VerifyEmail(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        await User.Profile.VerifyEmailAsync(VerifyCodeBox.Text.Trim());
        ShowProfile(await User.Profile.GetAsync());
        state.Log("Đã xác minh email.");
    });

    #endregion

    #region Password

    private async void ChangePassword(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        await User.Password.ChangeAsync(CurrentPasswordInput.Password, NewPasswordInput.Password);
        state.Log("Đã đổi mật khẩu.");
    });

    private async void SetPassword(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        await User.Password.SetAsync(NewPasswordInput.Password);
        state.Log("Đã đặt mật khẩu.");
    });

    private async void UpgradeGuest(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        await User.UpgradeGuestAsync(NewPasswordInput.Password, Ui.Optional(UpgradeNameBox));
        ShowProfile(await User.Profile.GetAsync());
        state.Log("Đã nâng cấp guest.");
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
        state.Log("Đã thu hồi phiên.");
        // Revoking the current session signs this window out; RunAsync handles that.
        if (User.SessionStatus == AccountSessionStatus.SignedIn)
            await ReloadSessionsAsync();
    });

    private async void RevokeOtherSessions(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        await User.Sessions.RevokeOthersAsync();
        await ReloadSessionsAsync();
        state.Log("Đã thu hồi các phiên khác.");
    });

    #endregion

    #region Identities

    private async void LoadIdentities(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        var identities = await User.Identities.GetAsync();
        state.Log($"Có mật khẩu: {identities.HasPassword}, social: [{string.Join(", ", identities.Providers)}], " +
                  $"guest: {identities.IsGuest}.");
    });

    private async void LinkIdentity(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        await User.Identities.LinkAsync(ProviderBox.Text.Trim(), TokenInput.Password,
            Ui.Optional(CurrentPasswordInput));
        state.Log("Đã liên kết.");
    });

    private async void UnlinkIdentity(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        await User.Identities.UnlinkAsync(ProviderBox.Text.Trim(), Ui.Optional(CurrentPasswordInput));
        state.Log("Đã gỡ liên kết.");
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
            state.Log("Đã lưu game data.");
        }
        catch (GameDataConflictException conflict)
        {
            ShowGameData(conflict.Current);
            state.Log("Xung đột: đang hiện bản mới nhất trên server, sửa lại rồi lưu.");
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
        if (MessageBox.Show(Window.GetWindow(this), "Yêu cầu xoá tài khoản đang đăng nhập trong cửa sổ này?",
                "Xoá tài khoản", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) !=
            MessageBoxResult.Yes)
            return;
        var token = Ui.Optional(TokenInput);
        var result = await current.RequestDeletionAsync(Ui.Optional(CurrentPasswordInput),
            token is null ? null : Ui.Optional(ProviderBox), token, Ui.Optional(AuthorizationCodeBox));
        await state.RoomView.LeaveAsync();
        await state.DisconnectAsync();
        state.ForgetUser();
        state.Log($"Tài khoản sẽ bị xoá sau {result.DeletableAt.LocalDateTime}.");
    });

    #endregion
}
