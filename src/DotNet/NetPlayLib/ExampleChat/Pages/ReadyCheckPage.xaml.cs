using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace ExampleChat.Pages;

/// <summary>A team or custom room is asking every player to accept.</summary>
public partial class ReadyCheckPage : UserControl, IPage
{
    #region Fields

    private readonly ClientState state;
    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromMilliseconds(250) };

    #endregion

    #region Constructors

    public ReadyCheckPage(ClientState state)
    {
        InitializeComponent();
        this.state = state;
        timer.Tick += (_, _) => ShowCountdown();
        Loaded += (_, _) => timer.Start();
        Unloaded += (_, _) => timer.Stop();
    }

    #endregion

    #region View

    public void Refresh()
    {
        var accepted = false;
        if (state.Team is { State: "ready" } team)
        {
            accepted = team.YouIndex >= 0 && team.YouIndex < team.Members.Count && team.Members[team.YouIndex].Ready;
            ProgressText.Text = $"{team.Members.Count(member => member.Ready)}/{team.Members.Count} đã sẵn sàng";
        }
        else if (state.CustomRoom is { State: "ready" } room)
        {
            var humans = room.Members.Where(member => !member.IsBot).ToList();
            accepted = humans.Any(member => member.MemberId == state.Matchmaking?.UserId && member.Ready);
            ProgressText.Text = $"{humans.Count(member => member.Ready)}/{humans.Count} đã sẵn sàng";
        }

        Ui.Show(AcceptButton, !accepted);
        ShowCountdown();
    }

    // The deadline is in Unix milliseconds, 0 if there is none.
    private void ShowCountdown()
    {
        var deadline = state.Team is { State: "ready" } team ? team.ReadyDeadline
            : state.CustomRoom?.ReadyDeadline ?? 0;
        var left = deadline - DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        CountdownText.Text = deadline == 0 ? "" : $"{Math.Max(0, (left + 999) / 1000)}";
    }

    #endregion

    #region Actions

    private async void Accept(object sender, RoutedEventArgs e) => await state.RunAsync(() => AnswerAsync(true));

    private async void Decline(object sender, RoutedEventArgs e) => await state.RunAsync(() => AnswerAsync(false));

    private Task AnswerAsync(bool ready)
    {
        if (state.Team is { State: "ready" } team)
            return state.Connected.Team.SetReadyAsync(team.GameCode, team.ReadyId, ready);
        var room = state.CustomRoom ?? throw new InvalidOperationException("Không có lượt sẵn sàng nào.");
        return state.Connected.Custom.SetReadyAsync(room.GameCode, room.CustomMatchId, room.ReadyId, ready);
    }

    #endregion
}
