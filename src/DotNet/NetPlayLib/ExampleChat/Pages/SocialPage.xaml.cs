using System.Windows;
using System.Windows.Controls;

namespace ExampleChat.Pages;

/// <summary>Signs in with a token of a social provider.</summary>
public partial class SocialPage : UserControl, IPage
{
    #region Fields

    private readonly ClientState state;

    #endregion

    #region Constructors

    public SocialPage(ClientState state)
    {
        InitializeComponent();
        this.state = state;
        Unloaded += (_, _) => TokenInput.Clear();
    }

    #endregion

    #region View

    public void Refresh()
    {
    }

    #endregion

    #region Sign-in

    private async void Login(object sender, RoutedEventArgs e) => await state.SignInAsync(async () =>
    {
        var result = await state.Account().LoginSocialAsync(ProviderBox.Text.Trim(), TokenInput.Password,
            Ui.Optional(DisplayNameBox));
        state.Log(result.Created ? "Đã tạo tài khoản mới." : "Đã đăng nhập tài khoản có sẵn.");
        return result.User;
    });

    #endregion
}
