using System.Windows;
using System.Windows.Controls;

namespace ExampleChat.Pages;

/// <summary>Asks for a reset code, then sets a new password with it.</summary>
public partial class ForgotPasswordPage : UserControl, IPage
{
    #region Fields

    private readonly ClientState state;

    #endregion

    #region Constructors

    public ForgotPasswordPage(ClientState state)
    {
        InitializeComponent();
        this.state = state;
        Unloaded += (_, _) =>
        {
            CodeBox.Clear();
            PasswordInput.Clear();
        };
    }

    #endregion

    #region View

    public void Refresh()
    {
    }

    private void OpenSignIn(object sender, RoutedEventArgs e) => state.Open(AppPage.SignIn);

    #endregion

    #region Reset

    private async void RequestPasswordReset(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        await state.Account().RequestPasswordResetAsync(EmailBox.Text.Trim());
        state.Alert("Nếu email tồn tại, mã đã được gửi.");
    });

    private async void ResetPassword(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        await state.Account().ResetPasswordAsync(EmailBox.Text.Trim(), CodeBox.Text.Trim(), PasswordInput.Password);
        state.Alert("Đã đặt lại mật khẩu.");
        state.Open(AppPage.SignIn);
    });

    #endregion
}
