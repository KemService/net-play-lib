using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using NetPlayLib.GameMatchMaking;

namespace ExampleChat.Pages;

/// <summary>Connected and not in a queue, team or room.</summary>
public partial class LobbyPage : UserControl, IPage
{
    #region Fields

    private readonly ClientState state;
    private bool refreshing;

    private JsonElement? UserData => Ui.Json(UserDataBox);

    #endregion

    #region Constructors

    public LobbyPage(ClientState state)
    {
        InitializeComponent();
        this.state = state;
    }

    #endregion

    #region View

    public void Refresh()
    {
        TitleText.Text = state.Page switch
        {
            AppPage.Team => "Đội",
            AppPage.Custom => "Phòng tự tạo",
            _ => "Chơi đơn"
        };
        Ui.Show(SoloPanel, state.Page == AppPage.Solo);
        Ui.Show(TeamPanel, state.Page == AppPage.Team);
        Ui.Show(CustomPanel, state.Page == AppPage.Custom);
        Ui.Show(OfflinePanel, state.Matchmaking is null);
        Ui.Show(OnlinePanel, state.Matchmaking is not null);

        refreshing = true;
        if (!ReferenceEquals(GameBox.ItemsSource, state.Games))
            GameBox.ItemsSource = state.Games;
        GameBox.SelectedValue = state.Settings.GameCode;
        refreshing = false;

        ShowModes(SoloModeBox, state.SoloModes, state.Settings.SoloMode);
        ShowModes(TeamModeBox, state.TeamModes, state.Settings.TeamMode);
        ShowModes(CustomModeBox, state.CustomModes, state.Settings.CustomMode);

        Ui.Show(NoModeText,
            state.SoloModes.Count == 0 && state.TeamModes.Count == 0 && state.CustomModes.Count == 0);

        BanText.Text = state.Ban is { Banned: true, Ban: { } ban }
            ? $"Bạn đang bị ban ({ban.Scope}): {ban.Reason}" +
              (ban.ExpiresAt is { } until ? $" · đến {until.LocalDateTime}" : " · vĩnh viễn")
            : "";
        Ui.Show(BanText, BanText.Text.Length > 0);

        Ui.Fill(PublicRoomList, state.PublicRooms.Select(room => ((object)room.CustomMatchId,
            $"{room.Mode} ({room.Region}) · {room.MemberCount}/{room.Capacity} · {room.CustomMatchId}")));
    }

    private static void ShowModes(ComboBox box, IReadOnlyList<MatchmakingMode> modes, string last)
    {
        if (ReferenceEquals(box.ItemsSource, modes))
            return;
        box.ItemsSource = modes;
        box.SelectedValue = last;
        if (box.SelectedIndex < 0 && modes.Count > 0)
            box.SelectedIndex = 0;
    }

    private static string Mode(ComboBox box) =>
        box.SelectedValue as string ?? throw new InvalidOperationException("Game này chưa có mode để chọn.");

    #endregion

    #region Game and connection

    private async void GameChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!refreshing && GameBox.SelectedValue is string code)
            await state.RunAsync(() => state.SelectGameAsync(code));
    }

    private async void Reload(object sender, RoutedEventArgs e) => await state.RunAsync(state.LoadLobbyAsync);

    private async void Connect(object sender, RoutedEventArgs e) => await state.RunAsync(state.ConnectAsync);

    private async void Disconnect(object sender, RoutedEventArgs e) => await state.RunAsync(state.DisconnectAsync);

    #endregion

    #region Solo and team

    private async void FindSolo(object sender, RoutedEventArgs e) => await state.RunAsync(() =>
    {
        state.Settings.SoloMode = Mode(SoloModeBox);
        state.Settings.Save();
        return state.Connected.Solo.FindAsync(state.GameCode, state.Settings.SoloMode, state.Region, UserData);
    });

    private async void CreateTeam(object sender, RoutedEventArgs e) => await state.RunAsync(() =>
    {
        state.Settings.TeamMode = Mode(TeamModeBox);
        state.Settings.Save();
        return state.Connected.Team.CreateAsync(state.GameCode, state.Settings.TeamMode, state.Region, UserData);
    });

    private async void JoinTeam(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        await state.Connected.Team.JoinAsync(state.GameCode, TeamCodeBox.Text.Trim(), UserData);
        TeamCodeBox.Clear();
    });

    #endregion

    #region Custom room

    private async void CreateCustom(object sender, RoutedEventArgs e) => await state.RunAsync(() =>
    {
        state.Settings.CustomMode = Mode(CustomModeBox);
        state.Settings.Save();
        return state.Connected.Custom.CreateAsync(state.GameCode, state.Settings.CustomMode,
            PublicBox.IsChecked == true, state.Region, UserData);
    });

    private async void JoinByInvite(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        await state.Connected.Custom.JoinByInviteAsync(state.GameCode, CustomCodeBox.Text.Trim(), UserData);
        CustomCodeBox.Clear();
    });

    private async void ListRooms(object sender, RoutedEventArgs e) => await state.RunAsync(state.LoadPublicRoomsAsync);

    private async void JoinPublicRoom(object sender, RoutedEventArgs e) => await state.RunAsync(() =>
        state.Connected.Custom.JoinPublicRoomAsync(state.GameCode,
            Ui.Selected<string>(PublicRoomList, "Chọn một phòng."), UserData));

    #endregion
}
