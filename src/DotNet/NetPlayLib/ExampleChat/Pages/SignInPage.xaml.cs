using System.Windows;
using System.Windows.Controls;
using NetPlayLib;
using NetPlayLib.AccountService;
using NetPlayLib.AccountService.Session;

namespace ExampleChat.Pages;

/// <summary>Shown before anyone is signed in or connected.</summary>
public partial class SignInPage : UserControl, IPage
{
    #region Fields

    private readonly ClientState state;

    #endregion

    #region Constructors

    public SignInPage(ClientState state)
    {
        InitializeComponent();
        this.state = state;
        var settings = state.Settings;
        AccountUrlBox.Text = settings.AccountUrl;
        MatchmakingUrlBox.Text = settings.MatchmakingUrl;
        RelayUrlBox.Text = settings.RelayUrl;
        RegionBox.Text = settings.Region;
        SecureRelayBox.IsChecked = settings.SecureRelay;
        ProfileBox.Text = state.ProfileName;
        // Passwords and tokens do not stay on the page after it is left.
        Unloaded += (_, _) =>
        {
            PasswordInput.Clear();
            SocialTokenInput.Clear();
            ResetPasswordInput.Clear();
        };
    }

    #endregion

    #region View

    public void Refresh()
    {
    }

    #endregion

    #region Settings

    private void Apply()
    {
        var settings = state.Settings;
        settings.AccountUrl = AccountUrlBox.Text.Trim();
        settings.MatchmakingUrl = MatchmakingUrlBox.Text.Trim();
        settings.RelayUrl = RelayUrlBox.Text.Trim();
        settings.Region = RegionBox.Text.Trim();
        settings.SecureRelay = SecureRelayBox.IsChecked == true;
        settings.Save();
        state.UseProfile(ProfileBox.Text.Trim());
    }

    private async void SettingsChanged(object sender, RoutedEventArgs e) => await state.RunAsync(() =>
    {
        Apply();
        return Task.CompletedTask;
    });

    private AccountClient Account()
    {
        Apply();
        return state.Account();
    }

    #endregion

    #region Sign-in

    private async void Login(object sender, RoutedEventArgs e) => await state.SignInAsync(() =>
        Account().LoginAsync(UserNameBox.Text.Trim(), PasswordInput.Password));

    private async void Register(object sender, RoutedEventArgs e) => await state.SignInAsync(() =>
        Account().RegisterAsync(UserNameBox.Text.Trim(), PasswordInput.Password,
            Ui.Optional(DisplayNameBox), Ui.Optional(EmailBox)));

    private async void RegisterGuest(object sender, RoutedEventArgs e) => await state.SignInAsync(() =>
        Account().RegisterGuestAsync(Ui.Optional(DisplayNameBox)));

    private async void LoginSavedGuest(object sender, RoutedEventArgs e) => await state.SignInAsync(async () =>
    {
        Apply();
        var saved = await SavedSession.LoadAsync(state.SessionStore);
        return saved is { IsGuest: true }
            ? await new AccountClient(saved, state.SessionStore).LoginGuestAsync(saved)
            : throw new InvalidOperationException("Profile này không có guest đã lưu.");
    });

    private async void ContinueSession(object sender, RoutedEventArgs e) => await state.SignInAsync(async () =>
    {
        Apply();
        return await AccountClient.ContinueSessionAsync(state.SessionStore)
               ?? throw new InvalidOperationException("Không còn phiên dùng được, hãy đăng nhập lại.");
    });

    private async void LoginSocial(object sender, RoutedEventArgs e) => await state.SignInAsync(async () =>
    {
        var result = await Account().LoginSocialAsync(SocialProviderBox.Text.Trim(), SocialTokenInput.Password,
            Ui.Optional(DisplayNameBox));
        state.Log(result.Created ? "Đã tạo tài khoản mới." : "Đã đăng nhập tài khoản có sẵn.");
        return result.User;
    });

    private async void ConnectAnonymously(object sender, RoutedEventArgs e) => await state.RunAsync(() =>
    {
        Apply();
        return state.ConnectAsync();
    });

    #endregion

    #region Forgotten password and health

    private async void RequestPasswordReset(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        await Account().RequestPasswordResetAsync(ResetEmailBox.Text.Trim());
        state.Log("Nếu email tồn tại, mã đã được gửi.");
    });

    private async void ResetPassword(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        await Account().ResetPasswordAsync(
            ResetEmailBox.Text.Trim(), ResetCodeBox.Text.Trim(), ResetPasswordInput.Password);
        state.Log("Đã đặt lại mật khẩu.");
    });

    private async void CheckHealth(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
        state.Log($"Account Service: {await Account().CheckHealthAsync()}"));

    #endregion
}
