using System.Windows;
using System.Windows.Controls;

namespace ExampleChat.Pages;

/// <summary>Creates a username account.</summary>
public partial class RegisterPage : UserControl, IPage
{
    #region Fields

    private readonly ClientState state;

    #endregion

    #region Constructors

    public RegisterPage(ClientState state)
    {
        InitializeComponent();
        this.state = state;
        Unloaded += (_, _) =>
        {
            PasswordInput.Clear();
            ConfirmInput.Clear();
        };
    }

    #endregion

    #region View

    public void Refresh()
    {
    }

    private void OpenSignIn(object sender, RoutedEventArgs e) => state.Open(AppPage.SignIn);

    #endregion

    #region Registration

    private async void Register(object sender, RoutedEventArgs e) => await state.SignInAsync(() =>
        PasswordInput.Password == ConfirmInput.Password
            ? state.Account().RegisterAsync(UserNameBox.Text.Trim(), PasswordInput.Password,
                Ui.Optional(DisplayNameBox), Ui.Optional(EmailBox))
            : throw new InvalidOperationException("Hai lần nhập mật khẩu không khớp."));

    #endregion
}
