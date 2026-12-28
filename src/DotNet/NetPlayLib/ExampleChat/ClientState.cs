using System.IO;
using NetPlayLib.AccountService;

namespace ExampleChat;

/// <summary>A page the player opened on top of the one their state asks for.</summary>
public enum Overlay
{
    None,
    Account,
    Direct
}

/// <summary>
/// One player: its profile, account session, matchmaking connection and match room. The pages read it and
/// call its actions; <see cref="Changed"/> tells the window to show the right page again.
/// </summary>
public sealed partial class ClientState
{
    #region Fields

    private FileSessionStore? store;

    public AppSettings Settings { get; }
    public RoomView RoomView { get; }
    public Overlay Overlay { get; private set; }
    public string ProfileName => store?.Profile ?? "";

    public event Action? Changed;
    public event Action<string>? Logged;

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
    }

    #endregion

    #region Actions

    public void Log(string text) => Logged?.Invoke(text);

    public void Notify() => Changed?.Invoke();

    /// <summary>Runs a button action and writes its failure to the log instead of crashing the app.</summary>
    public async Task RunAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (Exception error)
        {
            Log(Ui.Describe(error));
        }

        // Revoking the current session or an expired one signs this window out.
        if (User is { } signed && signed.SessionStatus != AccountSessionStatus.SignedIn)
        {
            await DisconnectAsync();
            ForgetUser();
            Log("Phiên đăng nhập đã kết thúc.");
        }

        Notify();
    }

    public void Open(Overlay overlay)
    {
        Overlay = overlay;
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
