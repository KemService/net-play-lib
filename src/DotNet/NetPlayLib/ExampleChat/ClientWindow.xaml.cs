using System.Windows;
using ExampleChat.Pages;

namespace ExampleChat;

/// <summary>One player. Shows the single page that fits what the player is doing.</summary>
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
        state.Changed += ShowPage;
        state.Logged += Log;
        Closed += (_, _) => state.Close();
        ShowPage();
    }

    #endregion

    #region Pages

    // The order is the priority: what needs an answer now comes first.
    private object SelectPage()
    {
        if (state.ReadyCheck)
            return readyCheck;
        if (roomView.IsOpen)
            return roomView;
        if (state is { Overlay: Overlay.Account, User: not null })
            return account;
        if (state.Overlay == Overlay.Direct)
            return direct;
        if (state.Searching)
            return searching;
        if (state.Team is not null)
            return team;
        if (state.CustomRoom is not null)
            return customRoom;
        return state.User is not null || state.Matchmaking is not null ? lobby : signIn;
    }

    private void ShowPage()
    {
        var page = SelectPage();
        (page as IPage)?.Refresh();
        if (!ReferenceEquals(PageHost.Content, page))
        {
            PageHost.Content = page;
            if (page == account)
                account.Load();
        }

        var player = state.Profile is { } profile
            ? $"{profile.DisplayName}{(state.User?.IsGuest == true ? " (guest)" : "")}"
            : state.Matchmaking is { } anonymous ? $"Ẩn danh · {anonymous.UserId}" : "Chưa đăng nhập";
        var link = state.Matchmaking is null ? "○ chưa kết nối" : "● đã kết nối";
        HeaderText.Text = $"{player} · {link}";
        Title = $"ExampleChat {state.ProfileName} · {player}";
        Ui.Show(RejoinPanel, roomView is { Rejoinable: not null, IsOpen: false });
        Ui.Show(AccountButton, state.User is not null);
        Ui.Show(LogoutButton, state.User is not null || state.Matchmaking is not null);
        LogoutButton.Content = state.User is null ? "Ngắt kết nối" : "Đăng xuất";
    }

    #endregion

    #region Header and log

    private void OpenAccount(object sender, RoutedEventArgs e) => state.Open(Overlay.Account);

    private void OpenDirect(object sender, RoutedEventArgs e) => state.Open(Overlay.Direct);

    private void OpenWindow(object sender, RoutedEventArgs e) => new ClientWindow().Show();

    private async void Logout(object sender, RoutedEventArgs e) =>
        await state.RunAsync(() => state.User is null ? state.DisconnectAsync() : state.LogoutAsync());

    private async void Rejoin(object sender, RoutedEventArgs e)
    {
        RejoinPanel.IsEnabled = false;
        await state.RunAsync(roomView.RejoinAsync);
        RejoinPanel.IsEnabled = true;
    }

    private void ForgetSeat(object sender, RoutedEventArgs e)
    {
        roomView.ForgetSeat();
        state.Notify();
    }

    private void Log(string text)
    {
        Ui.Log(LogList, text);
        LastLogText.Text = (string)LogList.Items[^1];
    }

    #endregion
}
