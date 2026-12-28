using System.Windows;
using System.Windows.Controls;
using NetPlayLib.AccountService;

namespace ExampleChat.Pages;

/// <summary>Signs in with a username and password, or with the saved session.</summary>
public partial class SignInPage : UserControl, IPage
{
    #region Fields

    private readonly ClientState state;

    #endregion

    #region Constructors

    public SignInPage(ClientState state)
    {
        InitializeComponent();
        this.state = state;
        // Passwords do not stay on the page after it is left.
        Unloaded += (_, _) => PasswordInput.Clear();
    }

    #endregion

    #region View

    public void Refresh()
    {
    }

    private void OpenRegister(object sender, RoutedEventArgs e) => state.Open(AppPage.Register);

    private void OpenForgotPassword(object sender, RoutedEventArgs e) => state.Open(AppPage.ForgotPassword);

    #endregion

    #region Sign-in

    private async void Login(object sender, RoutedEventArgs e) => await state.SignInAsync(() =>
        state.Account().LoginAsync(UserNameBox.Text.Trim(), PasswordInput.Password));

    private async void ContinueSession(object sender, RoutedEventArgs e) => await state.SignInAsync(async () =>
        await AccountClient.ContinueSessionAsync(state.SessionStore)
        ?? throw new InvalidOperationException("Không còn phiên dùng được, hãy đăng nhập lại."));

    #endregion
}
