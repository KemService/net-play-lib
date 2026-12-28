using System.Windows;
using System.Windows.Controls;

namespace ExampleChat;

/// <summary>A popup with a message and a few buttons.</summary>
public partial class Dialog : Window
{
    #region Fields

    private int chosen = -1;

    #endregion

    #region Constructors

    private Dialog(string title, string message, string[] choices)
    {
        InitializeComponent();
        Title = title;
        MessageText.Text = message;
        for (var index = 0; index < choices.Length; index++)
        {
            // The first button answers Enter and the last one Escape.
            var button = new Button
            {
                Content = choices[index],
                Tag = index,
                IsDefault = index == 0,
                IsCancel = index == choices.Length - 1
            };
            if (index == 0)
                button.Style = (Style)FindResource("Primary");
            button.Click += Choose;
            ButtonPanel.Children.Add(button);
        }
    }

    #endregion

    #region Popup

    /// <summary>Returns the index of the pressed button, or -1 when the popup was closed another way.</summary>
    public static int Ask(Window owner, string title, string message, params string[] choices)
    {
        var dialog = new Dialog(title, message, choices) { Owner = owner };
        dialog.ShowDialog();
        return dialog.chosen;
    }

    /// <summary>
    /// Shows <paramref name="message"/> while the work runs, then its result in the same popup. Closing the popup
    /// early cancels the work.
    /// </summary>
    public static void Wait(Window owner, string title, string message, Func<CancellationToken, Task<string>> work)
    {
        var dialog = new Dialog(title, message, ["Huỷ"]) { Owner = owner };
        using var closing = new CancellationTokenSource();
        dialog.Loaded += async (_, _) =>
        {
            Ui.Show(dialog.WaitBar, true);
            dialog.MessageText.Text = await work(closing.Token);
            Ui.Show(dialog.WaitBar, false);
            ((Button)dialog.ButtonPanel.Children[0]).Content = "Đóng";
        };
        dialog.ShowDialog();
        closing.Cancel();
    }

    private void Choose(object sender, RoutedEventArgs e)
    {
        chosen = (int)((Button)sender).Tag;
        Close();
    }

    #endregion
}
