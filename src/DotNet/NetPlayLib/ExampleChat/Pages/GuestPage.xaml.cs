using System.Windows;
using System.Windows.Controls;
using NetPlayLib.AccountService;
using NetPlayLib.AccountService.Session;

namespace ExampleChat.Pages;

/// <summary>Plays without a username: a new or saved guest, or anonymously.</summary>
public partial class GuestPage : UserControl, IPage
{
    #region Fields

    private readonly ClientState state;

    #endregion

    #region Constructors

    public GuestPage(ClientState state)
    {
        InitializeComponent();
        this.state = state;
    }

    #endregion

    #region View

    public void Refresh()
    {
        var saved = state.Profiles.HasGuest;
        SavedButton.IsEnabled = saved;
        var others = string.Join(", ", FileSessionStore.ProfilesWithGuest().Where(name => name != state.ProfileName));
        SavedText.Text = saved
            ? $"Profile {state.ProfileName} có guest đã lưu."
            : $"Profile {state.ProfileName} chưa có guest." +
              (others.Length > 0 ? $" Guest đang lưu ở profile {others}: đổi profile ở trang Cấu hình server." : "");
    }

    #endregion

    #region Sign-in

    private async void RegisterGuest(object sender, RoutedEventArgs e)
    {
        // The token of the guest being replaced cannot be fetched again.
        if (state.Profiles.HasGuest && Dialog.Ask(Window.GetWindow(this)!, "Tạo guest mới",
                $"Profile {state.ProfileName} đã có guest. Tạo guest mới thì không vào lại guest cũ được nữa.",
                "Không", "Tạo guest mới") != 1)
            return;
        await state.SignInAsync(() => state.Account().RegisterGuestAsync(Ui.Optional(DisplayNameBox)));
    }

    private async void LoginSavedGuest(object sender, RoutedEventArgs e) => await state.SignInAsync(async () =>
    {
        var saved = await SavedSession.LoadAsync(state.Profiles.Guest);
        return saved is { IsGuest: true }
            ? await new AccountClient(saved, state.SessionStore).LoginGuestAsync(saved)
            : throw new InvalidOperationException("Profile này không có guest đã lưu.");
    });

    private async void ConnectAnonymously(object sender, RoutedEventArgs e) =>
        await state.RunAsync(state.ConnectAsync);

    #endregion
}
