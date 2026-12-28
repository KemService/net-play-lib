using System.Windows;
using System.Windows.Controls;
using NetPlayLib.GameMatchMaking.Custom;

namespace ExampleChat.Pages;

/// <summary>In a custom room that is not starting.</summary>
public partial class CustomRoomPage : UserControl, IPage
{
    #region Fields

    private readonly ClientState state;
    private string? shownRoom;

    private CustomRoomSnapshot Room => state.CustomRoom ?? throw new InvalidOperationException("Chưa ở phòng nào.");

    private string Member => Ui.Selected<string>(MemberList, "Chọn một thành viên.");

    #endregion

    #region Constructors

    public CustomRoomPage(ClientState state)
    {
        InitializeComponent();
        this.state = state;
    }

    #endregion

    #region View

    public void Refresh()
    {
        if (state.CustomRoom is not { } room)
            return;
        if (shownRoom != $"{room.CustomMatchId}")
        {
            shownRoom = $"{room.CustomMatchId}";
            TeamBox.Clear();
            MemberList.Items.Clear();
        }

        var me = state.Matchmaking?.UserId;
        var mode = state.CustomModes.FirstOrDefault(item => item.ModeId == room.Mode)?.DisplayName ?? room.Mode;
        var host = room.HostId == me;
        var away = room.Members.Any(member => member.MemberId == me && member.Away);
        var waiting = room.State == "waiting";

        TitleText.Text = $"Phòng · {mode} ({room.Region})";
        StatusText.Text = $"{(room.Public ? "Public" : "Private")} · " + room.State switch
        {
            "waiting" => host ? "bấm Bắt đầu khi đã đủ người." : "chờ chủ phòng bắt đầu.",
            "in_match" => away ? "đang trong trận." : "đã quay lại, chờ trận kết thúc.",
            _ => room.State
        };
        CodeBox.Text = state.RoomCode ?? "";
        Ui.Show(CodePanel, CodeBox.Text.Length > 0);
        Ui.Fill(MemberList, room.Members.OrderBy(member => member.Team).Select(member => ((object)member.MemberId,
            $"Đội {member.Team} · {member.MemberId}" +
            (member.MemberId == me ? " (bạn)" : "") +
            (member.MemberId == room.HostId ? " ★" : "") +
            (member.IsBot ? " · bot" : "") +
            (member.Away ? " · vắng" : ""))));

        Ui.Show(TeamPanel, waiting);
        Ui.Show(StartButton, host && waiting);
        Ui.Show(ReturnButton, room.State == "in_match" && away);
        Ui.Show(HostPanel, host && waiting);
    }

    #endregion

    #region Members

    private async void ChangeTeam(object sender, RoutedEventArgs e) => await state.RunAsync(() =>
        state.Connected.Custom.ChangeTeamAsync(Room.GameCode, Room.CustomMatchId,
            Ui.Number(TeamBox) ?? throw new InvalidOperationException("Nhập số đội.")));

    private async void Return(object sender, RoutedEventArgs e) => await state.RunAsync(() =>
        state.Connected.Custom.ReturnAsync(Room.GameCode, Room.CustomMatchId));

    private async void Leave(object sender, RoutedEventArgs e) => await state.RunAsync(() =>
        state.Connected.Custom.LeaveAsync(Room.GameCode, Room.CustomMatchId));

    private async void CopyCode(object sender, RoutedEventArgs e) => await state.RunAsync(() =>
    {
        Clipboard.SetText(CodeBox.Text);
        return Task.CompletedTask;
    });

    #endregion

    #region Host actions

    private async void Start(object sender, RoutedEventArgs e) => await state.RunAsync(() =>
        state.Connected.Custom.StartAsync(Room.GameCode, Room.CustomMatchId));

    private async void AddBot(object sender, RoutedEventArgs e) => await state.RunAsync(() =>
        state.Connected.Custom.AddBotAsync(Room.GameCode, Room.CustomMatchId, Ui.Number(TeamBox)));

    private async void RemoveBot(object sender, RoutedEventArgs e) => await state.RunAsync(() =>
        state.Connected.Custom.RemoveBotAsync(Room.GameCode, Room.CustomMatchId, Member));

    private async void Kick(object sender, RoutedEventArgs e) => await state.RunAsync(() =>
        state.Connected.Custom.KickMemberAsync(Room.GameCode, Room.CustomMatchId, Member));

    private async void RotateCode(object sender, RoutedEventArgs e) => await state.RunAsync(() =>
        state.Connected.Custom.RotateInviteCodeAsync(Room.GameCode, Room.CustomMatchId));

    #endregion
}
