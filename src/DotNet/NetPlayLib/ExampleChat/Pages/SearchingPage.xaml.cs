using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace ExampleChat.Pages;

/// <summary>Waiting in a queue, or for a custom match to start.</summary>
public partial class SearchingPage : UserControl, IPage
{
    #region Fields

    private readonly ClientState state;
    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromSeconds(1) };

    #endregion

    #region Constructors

    public SearchingPage(ClientState state)
    {
        InitializeComponent();
        this.state = state;
        timer.Tick += (_, _) => ShowTime();
        Loaded += (_, _) => timer.Start();
        Unloaded += (_, _) => timer.Stop();
    }

    #endregion

    #region View

    public void Refresh()
    {
        var starting = state.CustomRoom?.State == "starting";
        TitleText.Text = starting ? "Đang bắt đầu trận…" : "Đang tìm trận…";
        DetailText.Text = state.Queued is { } queued ? $"{queued.Mode} · {queued.Region}" : "";
        Ui.Show(CancelButton, !starting);
        ShowTime();
    }

    private void ShowTime()
    {
        if (state.Queued is not { } queued)
        {
            TimeText.Text = "";
            return;
        }

        var waited = TimeSpan.FromSeconds(Math.Max(0, DateTimeOffset.UtcNow.ToUnixTimeSeconds() - queued.QueuedAt));
        TimeText.Text = $"{waited:mm\\:ss}" +
                        (queued.MaxWaitSec > 0 ? $" / {TimeSpan.FromSeconds(queued.MaxWaitSec):mm\\:ss}" : "");
    }

    #endregion

    #region Actions

    private async void Cancel(object sender, RoutedEventArgs e) => await state.RunAsync(() =>
        state.Team is { } team
            ? state.Connected.Team.CancelAsync(team.GameCode)
            : state.Connected.Solo.CancelAsync());

    #endregion
}
