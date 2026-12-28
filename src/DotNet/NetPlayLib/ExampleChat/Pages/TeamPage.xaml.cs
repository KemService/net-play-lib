using System.Windows;
using System.Windows.Controls;
using NetPlayLib.GameMatchMaking.Team;

namespace ExampleChat.Pages;

/// <summary>In a team that is not searching.</summary>
public partial class TeamPage : UserControl, IPage
{
    #region Fields

    private readonly ClientState state;

    private TeamSnapshot Team => state.Team ?? throw new InvalidOperationException("Chưa có đội.");

    #endregion

    #region Constructors

    public TeamPage(ClientState state)
    {
        InitializeComponent();
        this.state = state;
    }

    #endregion

    #region View

    public void Refresh()
    {
        if (state.Team is not { } team)
            return;
        var mode = state.TeamModes.FirstOrDefault(item => item.ModeId == team.Mode)?.DisplayName ?? team.Mode;
        var leader = team.YouIndex == team.LeaderIndex;
        var away = team.YouIndex >= 0 && team.YouIndex < team.Members.Count && team.Members[team.YouIndex].Away;

        TitleText.Text = $"Đội · {mode} ({team.Region})";
        StatusText.Text = team.State switch
        {
            "waiting" => leader ? "Bấm Tìm trận khi đội đã đủ người." : "Chờ đội trưởng tìm trận.",
            "in_match" => away ? "Đội đang trong trận." : "Đã quay lại, chờ trận kết thúc.",
            _ => $"Trạng thái: {team.State}"
        };
        CodeBox.Text = state.TeamCode ?? "";
        Ui.Show(CodePanel, CodeBox.Text.Length > 0);
        Ui.Fill(MemberList, team.Members.Select((member, index) => ((object)member.MemberId,
            member.MemberId +
            (index == team.YouIndex ? " (bạn)" : "") +
            (index == team.LeaderIndex ? " ★" : "") +
            (member.Away ? " · vắng" : ""))));

        Ui.Show(FindButton, leader && team.State == "waiting");
        Ui.Show(ReturnButton, team.State == "in_match" && away);
        Ui.Show(LeaderPanel, leader && team.State == "waiting");
    }

    #endregion

    #region Actions

    private async void Find(object sender, RoutedEventArgs e) =>
        await state.RunAsync(() => state.Connected.Team.FindAsync(Team.GameCode));

    private async void Return(object sender, RoutedEventArgs e) =>
        await state.RunAsync(() => state.Connected.Team.ReturnAsync(Team.GameCode));

    private async void Leave(object sender, RoutedEventArgs e) =>
        await state.RunAsync(() => state.Connected.Team.LeaveAsync(Team.GameCode));

    private async void Kick(object sender, RoutedEventArgs e) => await state.RunAsync(() =>
        state.Connected.Team.KickMemberAsync(Team.GameCode,
            Ui.Selected<string>(MemberList, "Chọn một thành viên.")));

    private async void RotateCode(object sender, RoutedEventArgs e) =>
        await state.RunAsync(() => state.Connected.Team.RotateInviteCodeAsync(Team.GameCode));

    private async void CopyCode(object sender, RoutedEventArgs e) => await state.RunAsync(() =>
    {
        Clipboard.SetText(CodeBox.Text);
        return Task.CompletedTask;
    });

    #endregion
}
