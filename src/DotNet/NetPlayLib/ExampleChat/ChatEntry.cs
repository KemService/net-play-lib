using System.ComponentModel;

namespace ExampleChat;

/// <summary>One message in the chat.</summary>
public sealed class ChatEntry : INotifyPropertyChanged
{
    #region Fields

    private static readonly TimeSpan GroupTime = TimeSpan.FromMinutes(5);

    private readonly DateTime sentAt = DateTime.Now;

    public PeerAvatar Sender { get; }
    public string Text { get; }
    public bool Mine { get; }

    /// <summary>The other player of a private message, or <c>null</c> when everyone sees it.</summary>
    public ushort? PrivatePeer { get; }
    public bool IsPrivate => PrivatePeer is not null;

    /// <summary>The receiver of a private message this player sent.</summary>
    public PeerAvatar? Receiver { get; }

    /// <summary>The first message of a group shows the name and time, and the last one the avatar.</summary>
    public bool StartsGroup { get; }
    public bool EndsGroup { get; private set; } = true;

    public string Time => sentAt.ToString("HH:mm");
    public string FullTime => sentAt.ToString("G");

    public event PropertyChangedEventHandler? PropertyChanged;

    #endregion

    #region Constructors

    public ChatEntry(PeerAvatar sender, string text, bool mine, ushort? privatePeer, PeerAvatar? receiver,
        ChatEntry? previous)
    {
        Sender = sender;
        Text = text;
        Mine = mine;
        PrivatePeer = privatePeer;
        Receiver = receiver;
        StartsGroup = previous is null || previous.Sender != sender || previous.PrivatePeer != privatePeer ||
                      sentAt - previous.sentAt > GroupTime;
        if (!StartsGroup)
            previous!.Continue();
    }

    #endregion

    #region Grouping

    private void Continue()
    {
        EndsGroup = false;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(EndsGroup)));
    }

    #endregion
}
