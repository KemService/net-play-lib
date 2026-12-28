using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using ExampleChat.Pages;

namespace ExampleChat;

/// <summary>One player. The menu picks a page; what needs an answer now replaces it.</summary>
public partial class ClientWindow : Window
{
    #region Fields

    private readonly ClientState state;
    private readonly RoomView roomView = new();
    private readonly SignInPage signIn;
    private readonly LobbyPage lobby;
    private readonly TeamPage team;
    private readonly CustomRoomPage customRoom;
    private readonly ReadyCheckPage readyCheck;
    private readonly SearchingPage searching;
    private readonly AccountPage account;
    private readonly DirectRoomPage direct;
    private readonly RegisterPage register;
    private readonly GuestPage guest;
    private readonly SocialPage social;
    private readonly ForgotPasswordPage forgotPassword;
    private readonly ServerPage server;
    private List<NavItem> menu = [];
    private bool showing;
    private readonly DispatcherTimer busyDelay = new() { Interval = TimeSpan.FromMilliseconds(300) };
    private readonly Queue<string> alerts = new();
    private bool alerting;
    private bool rejoinOffered;

    #endregion

    #region Constructors

    public ClientWindow()
    {
        InitializeComponent();
        state = new ClientState(AppSettings.Load(), roomView);
        signIn = new SignInPage(state);
        lobby = new LobbyPage(state);
        team = new TeamPage(state);
        customRoom = new CustomRoomPage(state);
        readyCheck = new ReadyCheckPage(state);
        searching = new SearchingPage(state);
        account = new AccountPage(state);
        direct = new DirectRoomPage(state);
        register = new RegisterPage(state);
        guest = new GuestPage(state);
        social = new SocialPage(state);
        forgotPassword = new ForgotPasswordPage(state);
        server = new ServerPage(state);
        state.Changed += ShowPage;
        state.Logged += Log;
        state.Alerted += ShowAlert;
        state.BusyChanged += ShowBusy;
        busyDelay.Tick += (_, _) =>
        {
            busyDelay.Stop();
            BusyCard.Visibility = Visibility.Visible;
        };
        ContentRendered += (_, _) => ShowPage();
        Closed += (_, _) => state.Close();
        ShowPage();
    }

    #endregion

    #region Pages

    // A ready check and a running match cover whatever the menu says.
    private object SelectPage()
    {
        if (state.ReadyCheck)
            return readyCheck;
        if (roomView.IsOpen)
            return roomView;
        return state.Page switch
        {
            AppPage.SignIn => signIn,
            AppPage.Register => register,
            AppPage.Guest => guest,
            AppPage.Social => social,
            AppPage.ForgotPassword => forgotPassword,
            AppPage.Direct => direct,
            AppPage.Server => server,
            AppPage.Profile or AppPage.Security or AppPage.Sessions or AppPage.GameData => account,
            _ when state.Searching => searching,
            _ when state.Team is not null => team,
            _ when state.CustomRoom is not null => customRoom,
            _ => lobby
        };
    }

    private void ShowMenu()
    {
        var entries = Navigation.Menu(state);
        state.Page = Navigation.Resolve(state.Page, entries);
        showing = true;
        if (!menu.SequenceEqual(entries))
        {
            menu = entries;
            MenuList.Items.Clear();
            foreach (var entry in menu)
                MenuList.Items.Add(new ListBoxItem
                {
                    Content = entry.Title,
                    Tag = entry.Page,
                    Style = (Style)FindResource(entry.Page is null ? "NavHeader" : "NavEntry")
                });
        }

        MenuList.SelectedItem = MenuList.Items.Cast<ListBoxItem>().FirstOrDefault(item => Equals(item.Tag, state.Page));
        MenuList.IsEnabled = !state.ReadyCheck && !roomView.IsOpen;
        showing = false;
    }

    private void ShowPage()
    {
        ShowMenu();
        var page = SelectPage();
        (page as IPage)?.Refresh();
        if (!ReferenceEquals(PageHost.Content, page))
        {
            PageHost.Content = page;
            if (page == account)
                account.Load();
        }

        var player = state.Profile is { } profile
            ? $"{state.PlayerName}{(state.User?.IsGuest == true ? " (guest)" : "")}"
            : state.Matchmaking is { } anonymous ? $"Ẩn danh · {anonymous.UserId}" : "Chưa đăng nhập";
        var link = state.Matchmaking is null ? "○ chưa kết nối" : "● đã kết nối";
        HeaderText.Text = $"{player} · {link}";
        Title = $"ExampleChat {state.ProfileName} · {player}";
        ShowRejoin();
        Ui.Show(LogoutButton, state.User is not null || state.Matchmaking is not null);
        LogoutButton.Content = state.User is null ? "Ngắt kết nối" : "Đăng xuất";
    }

    #endregion

    #region Menu, header and log

    private void MenuChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!showing && MenuList.SelectedItem is ListBoxItem { Tag: AppPage page })
            state.Open(page);
    }

    private void OpenWindow(object sender, RoutedEventArgs e) => new ClientWindow().Show();

    private async void Logout(object sender, RoutedEventArgs e) =>
        await state.RunAsync(() => state.User is null ? state.DisconnectAsync() : state.LogoutAsync());

    private void ShowBusy()
    {
        if (!state.Busy)
        {
            busyDelay.Stop();
            BusyLayer.Visibility = Visibility.Collapsed;
            // A rejoin that became possible during the action is offered now.
            Dispatcher.BeginInvoke(ShowRejoin);
            return;
        }

        if (BusyLayer.Visibility == Visibility.Visible)
            return;
        BusyCard.Visibility = Visibility.Hidden;
        BusyLayer.Visibility = Visibility.Visible;
        busyDelay.Start();
    }

    // One popup at a time; what arrives meanwhile waits its turn.
    private void ShowAlert(string text)
    {
        alerts.Enqueue(text);
        if (!alerting)
            Dispatcher.BeginInvoke(ShowAlerts);
    }

    private void ShowAlerts()
    {
        if (alerting || !IsLoaded)
            return;
        alerting = true;
        while (IsLoaded && alerts.TryDequeue(out var text))
            Dialog.Ask(this, "Thông báo", text, "Đóng");
        alerting = false;
    }

    #endregion

    #region Rejoining

    // Offered once when a seat becomes free to take back; the menu button offers it again.
    private void ShowRejoin()
    {
        var possible = roomView is { Rejoinable: not null, IsOpen: false };
        Ui.Show(RejoinButton, possible);
        if (!possible)
        {
            rejoinOffered = false;
            return;
        }

        if (rejoinOffered || !IsLoaded || !IsVisible || state.Busy)
            return;
        rejoinOffered = true;
        Dispatcher.BeginInvoke(() => OfferRejoin(this, new RoutedEventArgs()));
    }

    private async void OfferRejoin(object sender, RoutedEventArgs e)
    {
        if (!IsLoaded || roomView is not { Rejoinable: not null, IsOpen: false })
            return;
        switch (Dialog.Ask(this, "Trận đang diễn ra", "Bạn còn một trận đang diễn ra.",
                    "Vào lại trận", "Bỏ trận này", "Để sau"))
        {
            case 0:
                await state.RunAsync(roomView.RejoinAsync);
                break;
            case 1:
                roomView.ForgetSeat();
                state.Notify();
                break;
        }
    }

    private void Log(string text)
    {
        Ui.Log(LogList, text);
        LastLogText.Text = (string)LogList.Items[^1];
    }

    #endregion
}
