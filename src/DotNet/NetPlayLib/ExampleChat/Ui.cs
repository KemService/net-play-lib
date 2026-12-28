using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using NetPlayLib.AccountService;
using NetPlayLib.GameMatchMaking;
using NetPlayLib.GameRelay;

namespace ExampleChat;

/// <summary>Small helpers shared by the windows.</summary>
internal static class Ui
{
    #region Logging

    private const int LogLimit = 500;

    public static void Log(ListBox log, string text)
    {
        log.Items.Add($"{DateTime.Now:HH:mm:ss}  {text}");
        while (log.Items.Count > LogLimit)
            log.Items.RemoveAt(0);
        log.ScrollIntoView(log.Items[^1]);
    }

    public static string Describe(Exception error) => error switch
    {
        AccountException account => $"{account.ErrorCode}: {account.Message}",
        MatchmakingException matchmaking => $"{matchmaking.ErrorCode}: {matchmaking.Message}",
        RelayException relay => $"{relay.ErrorCode}: {relay.Message}",
        _ => $"{error.GetType().Name}: {error.Message}"
    };

    /// <summary>Runs a button action and writes its failure to the log instead of crashing the app.</summary>
    public static async Task RunAsync(ListBox log, Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (Exception error)
        {
            Log(log, Describe(error));
        }
    }

    #endregion

    #region Lists

    /// <summary>Replaces the items of a list and keeps the selection, matched by key.</summary>
    public static void Fill(ListBox list, IEnumerable<(object Key, string Text)> items)
    {
        var selected = (list.SelectedItem as ListBoxItem)?.Tag;
        list.Items.Clear();
        foreach (var (key, text) in items)
            list.Items.Add(new ListBoxItem { Tag = key, Content = text, IsSelected = key.Equals(selected) });
    }

    public static T Selected<T>(ListBox list, string missing) =>
        (list.SelectedItem as ListBoxItem)?.Tag is T key ? key : throw new InvalidOperationException(missing);

    public static void Show(UIElement element, bool visible) =>
        element.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;

    #endregion

    #region Input

    public static string? Optional(TextBox box) => Optional(box.Text);

    public static string? Optional(PasswordBox box) => Optional(box.Password);

    private static string? Optional(string text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();

    public static JsonElement? Json(TextBox box)
    {
        if (Optional(box) is not { } text)
            return null;
        using var document = JsonDocument.Parse(text);
        return document.RootElement.Clone();
    }

    public static int? Number(TextBox box) => Optional(box) is { } text ? int.Parse(text) : null;

    #endregion
}
