using System.Windows;
using System.Windows.Controls;
using NetPlayLib.AccountService;

namespace ExampleChat.Pages;

/// <summary>Server addresses, region and the profile that keeps the session.</summary>
public partial class ServerPage : UserControl, IPage
{
    #region Fields

    private readonly ClientState state;

    #endregion

    #region Constructors

    public ServerPage(ClientState state)
    {
        InitializeComponent();
        this.state = state;
        // Edits that were not saved are dropped when the page is opened again.
        Loaded += (_, _) => Show(state.Settings, state.ProfileName);
    }

    #endregion

    #region View

    // A signed-in or connected player keeps using the old addresses, so the form is locked for them.
    public void Refresh()
    {
        var locked = state.User is not null || state.Matchmaking is not null;
        Form.IsEnabled = !locked;
        Ui.Show(LockedText, locked);
    }

    private void Show(AppSettings settings, string profile)
    {
        AccountUrlBox.Text = settings.AccountUrl;
        MatchmakingUrlBox.Text = settings.MatchmakingUrl;
        RelayUrlBox.Text = settings.RelayUrl;
        RegionBox.Text = settings.Region;
        SecureRelayBox.IsChecked = settings.SecureRelay;
        ProfileBox.Text = profile;
    }

    #endregion

    #region Settings

    private static string Url(TextBox box, string name, string scheme)
    {
        var text = box.Text.Trim();
        return Uri.TryCreate(text, UriKind.Absolute, out var url) && (url.Scheme == scheme || url.Scheme == scheme + "s")
            ? text
            : throw new InvalidOperationException($"{name} phải là địa chỉ {scheme}:// hoặc {scheme}s://.");
    }

    private async void Save(object sender, RoutedEventArgs e) => await state.RunAsync(() =>
    {
        var accountUrl = Url(AccountUrlBox, "Account URL", "http");
        var matchmakingUrl = Url(MatchmakingUrlBox, "Matchmaking URL", "ws");
        var relayUrl = Url(RelayUrlBox, "Relay HTTP URL", "http");
        state.UseProfile(ProfileBox.Text.Trim());

        var settings = state.Settings;
        settings.AccountUrl = accountUrl;
        settings.MatchmakingUrl = matchmakingUrl;
        settings.RelayUrl = relayUrl;
        settings.Region = RegionBox.Text.Trim();
        settings.SecureRelay = SecureRelayBox.IsChecked == true;
        settings.Save();
        state.Alert("Đã lưu cấu hình.");
        return Task.CompletedTask;
    });

    private void RestoreDefaults(object sender, RoutedEventArgs e) => Show(new AppSettings(), ProfileBox.Text);

    /// <summary>Checks the address in the box, saved or not.</summary>
    private async void CheckHealth(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        var account = new AccountClient(new Uri(Url(AccountUrlBox, "Account URL", "http")), state.SessionStore);
        state.Alert($"Account Service: {await account.CheckHealthAsync()}");
    });

    #endregion
}
