using System.IO;
using NetPlayLib.AccountService;

namespace ExampleChat;

/// <summary>
/// One player: its profile, account session, matchmaking connection and match room. The pages read it and
/// call its actions; <see cref="Changed"/> tells the window to show the right page again.
/// </summary>
public sealed partial class ClientState
{
    #region Fields

    private FileSessionStore? store;
    private int running;

    public AppSettings Settings { get; }
    public RoomView RoomView { get; }
    public AppPage Page { get; set; }
    public string ProfileName => store?.Profile ?? "";

    public event Action? Changed;
    public event Action<string>? Logged;
    public event Action<string>? Alerted;

    /// <summary>Whether an action is still running; <see cref="BusyChanged"/> tells when this may differ.</summary>
    public bool Busy => running > 0;
    public event Action? BusyChanged;

    #endregion

    #region Constructors

    public ClientState(AppSettings settings, RoomView roomView)
    {
        Settings = settings;
        RoomView = roomView;
        roomView.Changed += Notify;
        roomView.Ended += async () => await RunAsync(ReturnAfterRoomAsync);
        SelectFreeProfile();
        roomView.UseSeat(store!.LoadSeat());
        roomView.SeatChanged += SaveSeat;
        roomView.Noticed += Alert;
        roomView.Runner = RunAsync;
        roomView.MyName = () => PlayerName;
        roomView.MyAvatar = () => Avatar;
    }

    #endregion

    #region Actions

    public void Log(string text) => Logged?.Invoke(text);

    /// <summary>Logs the message and shows it in a popup.</summary>
    public void Alert(string text)
    {
        Log(text);
        Alerted?.Invoke(text);
    }

    public void Notify() => Changed?.Invoke();

    /// <summary>Runs a button action, showing progress, and reports its failure instead of crashing the app.</summary>
    public async Task RunAsync(Func<Task> action)
    {
        string? failure = null;
        running++;
        BusyChanged?.Invoke();
        try
        {
            try
            {
                await action();
            }
            catch (Exception error)
            {
                failure = Ui.Describe(error);
            }

            // Revoking the current session or an expired one signs this window out.
            if (User is { } signed && signed.SessionStatus != AccountSessionStatus.SignedIn)
            {
                await DisconnectAsync();
                ForgetUser();
                Alert("Phiên đăng nhập đã kết thúc.");
            }
        }
        finally
        {
            running--;
            BusyChanged?.Invoke();
        }

        Notify();
        if (failure is not null)
            Alert(failure);
    }

    public void Open(AppPage page)
    {
        Page = page;
        Notify();
    }

    #endregion

    #region Profile and window

    // Each window takes the first profile no other window holds.
    private void SelectFreeProfile()
    {
        for (var number = 1; store is null; number++)
            store = FileSessionStore.TryOpen($"p{number}");
    }

    public void UseProfile(string profile)
    {
        if (store?.Profile == profile)
            return;
        if (User is not null)
            throw new InvalidOperationException("Đăng xuất trước khi đổi profile.");
        var opened = FileSessionStore.TryOpen(profile)
                     ?? throw new InvalidOperationException("Profile đang được cửa sổ khác dùng.");
        store?.Dispose();
        store = opened;
        RoomView.UseSeat(opened.LoadSeat());
    }

    private void SaveSeat()
    {
        try
        {
            store?.SaveSeat(RoomView.Rejoinable);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            Log($"Không lưu được chỗ để vào lại trận. {Ui.Describe(error)}");
        }

        Notify();
    }

    public void Close()
    {
        RoomView.Close();
        var closing = Matchmaking;
        Matchmaking = null;
        closing?.Dispose();
        store?.Dispose();
    }

    #endregion
}
