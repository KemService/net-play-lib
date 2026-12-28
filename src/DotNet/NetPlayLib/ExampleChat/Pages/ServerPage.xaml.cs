using System.Windows;
using System.Windows.Controls;
using NetPlayLib.AccountService;
using NetPlayLib.GameMatchMaking;
using NetPlayLib.GameRelay.Http;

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

    // A signed-in or connected player keeps using the old addresses, so the fields are locked for them.
    // The check buttons keep working.
    public void Refresh()
    {
        var locked = state.User is not null || state.Matchmaking is not null;
        AccountUrlBox.IsEnabled = MatchmakingUrlBox.IsEnabled = RelayUrlBox.IsEnabled = !locked;
        OtherFields.IsEnabled = !locked;
        Ui.Show(LockedText, locked);
    }

    private void Show(AppSettings settings, string profile)
    {
        AccountUrlBox.Text = settings.AccountUrl;
        MatchmakingUrlBox.Text = settings.MatchmakingUrl;
        RelayUrlBox.Text = settings.RelayUrl;
        RegionBox.Text = settings.Region;
        MatchTransportBox.SelectedValue = settings.MatchTransport;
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
        settings.MatchTransport = MatchTransportBox.SelectedValue as string ?? "ws";
        settings.SecureRelay = SecureRelayBox.IsChecked == true;
        settings.Save();
        state.Alert("Đã lưu cấu hình.");
        return Task.CompletedTask;
    });

    private void RestoreDefaults(object sender, RoutedEventArgs e) => Show(new AppSettings(), ProfileBox.Text);

    #endregion

    #region Server check

    private void CheckAccount(object sender, RoutedEventArgs e) => Check("Account Service", CheckAccountAsync);

    private void CheckMatchmaking(object sender, RoutedEventArgs e) => Check("Matchmaking", CheckMatchmakingAsync);

    private void CheckRelay(object sender, RoutedEventArgs e) => Check("Relay", CheckRelayAsync);

    /// <summary>Checks the address in the box, saved or not, in a popup that waits and then shows the result.</summary>
    private void Check(string name, Func<CancellationToken, Task<string>> check) =>
        Dialog.Wait(Window.GetWindow(this)!, "Kiểm tra server", $"Đang kiểm tra {name}...",
            cancellationToken => DescribeAsync(name, check, cancellationToken));

    private static async Task<string> DescribeAsync(string name, Func<CancellationToken, Task<string>> check,
        CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(5));
        try
        {
            return $"✔ {name}: {await check(timeout.Token)}";
        }
        catch (Exception error)
        {
            return $"✘ {name}: {(timeout.IsCancellationRequested ? "không trả lời sau 5 giây." : Ui.Describe(error))}";
        }
    }

    private async Task<string> CheckAccountAsync(CancellationToken cancellationToken)
    {
        var account = new AccountClient(new Uri(Url(AccountUrlBox, "Account URL", "http")), state.SessionStore);
        return await account.CheckHealthAsync(cancellationToken);
    }

    // Matchmaking has no health endpoint for clients, so a short anonymous connection stands in for it.
    private async Task<string> CheckMatchmakingAsync(CancellationToken cancellationToken)
    {
        var options = new MatchmakingOptions(new Uri(Url(MatchmakingUrlBox, "Matchmaking URL", "ws")));
        try
        {
            await using var client = await MatchmakingClient.ConnectAnonymouslyAsync(options, cancellationToken);
            return "đang chạy, cho kết nối ẩn danh";
        }
        catch (MatchmakingException error) when (error.ErrorCode == "INVALID_REQUEST")
        {
            // The server answered: it runs, but asks for an account.
            return "đang chạy, cần đăng nhập";
        }
    }

    private async Task<string> CheckRelayAsync(CancellationToken cancellationToken)
    {
        using var http = new RelayHttpClient(new Uri(Url(RelayUrlBox, "Relay HTTP URL", "http")));
        var protocols = (await http.GetProtocolsAsync(cancellationToken)).Protocols;
        return protocols.Count == 0
            ? "đang chạy nhưng không bật transport nào"
            : "đang bật " + string.Join(", ", protocols.Select(item => $"{item.Name} (cổng {item.Port})"));
    }

    #endregion
}
