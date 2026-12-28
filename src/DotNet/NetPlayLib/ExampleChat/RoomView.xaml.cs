using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using NetPlayLib.GameRelay;
using NetPlayLib.GameRelay.Events;
using NetPlayLib.GameRelay.Room;

namespace ExampleChat;

/// <summary>One seat in a relay room. Used by the Direct room window and by a match.</summary>
public partial class RoomView : UserControl
{
    #region Fields

    private RelayClient? client;
    private RelayOptions? options;
    private string? reconnectToken;
    private string? shownRoom;

    // The relay only knows peer ids, so players tell each other their names and avatars with private game bytes.
    private static readonly byte[] NameTag = Encoding.UTF8.GetBytes("\0examplechat.name:");
    private static readonly byte[] AvatarTag = Encoding.UTF8.GetBytes("\0examplechat.avatar:");
    private const int NameLimit = 40;
    private const int FrameHeader = 3;
    private readonly Dictionary<ushort, string> names = [];
    private readonly Dictionary<ushort, PeerAvatar> avatars = [];

    private const int ChatLimit = 500;
    private readonly ObservableCollection<ChatEntry> chat = [];

    /// <summary>The name this player announces to the room; empty when they have none.</summary>
    public Func<string> MyName { get; set; } = () => "";

    /// <summary>The JPEG this player shows to the room, or <c>null</c>.</summary>
    public Func<byte[]?> MyAvatar { get; set; } = () => null;

    private RelayClient Client => client ?? throw new InvalidOperationException("Chưa vào phòng.");

    /// <summary>Whether this view holds a seat, connected or waiting to reconnect.</summary>
    public bool IsOpen => client is not null || reconnectToken is not null;

    /// <summary>The seat in a running match, which stays usable after leaving until the room closes.</summary>
    public RejoinSeat? Rejoinable { get; private set; }

    public event Action? Changed;

    /// <summary>The player left, or the server ended the seat, and there is no way back.</summary>
    public event Action? Ended;

    /// <summary><see cref="Rejoinable"/> changed and should be saved.</summary>
    public event Action? SeatChanged;

    /// <summary>Something happened that the player has to notice even after the room is gone.</summary>
    public event Action<string>? Noticed;

    /// <summary>Runs a button action; the window sets it to show progress and report failures.</summary>
    public Func<Func<Task>, Task> Runner { get; set; } = action => action();

    #endregion

    #region Constructors

    public RoomView()
    {
        InitializeComponent();
        ChatList.ItemsSource = chat;
    }

    #endregion

    #region Room lifetime

    /// <summary>Shows a room that was just joined, leaving the previous one first.</summary>
    public async Task AttachAsync(RelayClient joined, RelayOptions joinedWith)
    {
        await LeaveAsync();
        client = joined;
        options = joinedWith;
        reconnectToken = null;
        // A reconnect to the same room keeps its history; another room starts clean.
        var room = $"{joined.State.RoomId}";
        if (room != shownRoom)
            Forget();
        shownRoom = room;
        Avatar(joined.State.PeerId).SetPicture(AvatarImage.ReadStored(MyAvatar()));
        Log($"Đã vào phòng {joined.State.RoomId}, bạn là peer {joined.State.PeerId}.");
        Refresh();
        _ = ReadAsync(joined);
        await AnnounceAsync(joined, [.. joined.State.Players.Select(player => player.PeerId)]);
    }

    public async Task LeaveAsync()
    {
        reconnectToken = null;
        if (client is not { } leaving)
        {
            Refresh();
            return;
        }

        client = null;
        Refresh();
        try
        {
            await leaving.LeaveAsync();
        }
        finally
        {
            await leaving.DisposeAsync();
        }
        Log("Đã rời phòng.");
    }

    /// <summary>
    /// For a closing window: blocks so that the server hears it before the process exits. A lobby seat is
    /// freed; a seat in a running match is kept.
    /// </summary>
    public void Close()
    {
        var leaving = client;
        client = null;
        try
        {
            leaving?.Leave();
            leaving?.Dispose();
        }
        catch (Exception)
        {
            // The window is going away; there is nowhere left to report this.
        }
    }

    public void Log(string text) => Ui.Log(LogList, text);

    private Task RunAsync(Func<Task> action) => Runner(action);

    private void Forget()
    {
        names.Clear();
        avatars.Clear();
        chat.Clear();
        LogList.Items.Clear();
        Tabs.SelectedItem = ChatTab;
        ChatTab.Header = "Chat";
        PlayerList.Items.Clear();
        RecipientBox.Items.Clear();
        ChatBox.Clear();
        BytesBox.Clear();
        UserDataBox.Clear();
    }

    #endregion

    #region Rejoining

    /// <summary>Restores a seat saved by an earlier run.</summary>
    public void UseSeat(RejoinSeat? seat) => Rejoinable = seat;

    public void ForgetSeat() => SetSeat(null);

    public async Task RejoinAsync()
    {
        var seat = Rejoinable ?? throw new InvalidOperationException("Không có trận nào để vào lại.");
        var joinedWith = new RelayOptions(seat.Endpoint) { MaxPacketSizeBytes = seat.MaxPacketSizeBytes };
        try
        {
            await AttachAsync(await RelayClient.ReconnectAsync(joinedWith, seat.ReconnectToken), joinedWith);
        }
        catch (RelayException error) when (error.ErrorCode == "INVALID_TOKEN")
        {
            throw new InvalidOperationException(
                "Trận đã kết thúc, hoặc server chưa nhận ra kết nối cũ đã mất. Thử lại sau vài giây, hoặc bấm Bỏ.");
        }
    }

    private void SetSeat(RejoinSeat? seat)
    {
        if (Rejoinable == seat)
            return;
        Rejoinable = seat;
        SeatChanged?.Invoke();
    }

    private bool IsRejoinable(string? token) => token is not null && Rejoinable?.ReconnectToken == token;

    #endregion

    #region Events

    private async Task ReadAsync(RelayClient source)
    {
        try
        {
            await foreach (var message in source.ReadEventsAsync())
            {
                if (client != source)
                    return;
                if (message is GameMessage bytes && bytes.Payload.Span.StartsWith(NameTag))
                {
                    Learn(bytes.SenderPeerId, bytes.Payload.Span[NameTag.Length..]);
                    Refresh();
                    continue;
                }

                if (message is GameMessage picture && picture.Payload.Span.StartsWith(AvatarTag))
                {
                    // An empty or unusable picture leaves the letter.
                    Avatar(picture.SenderPeerId)
                        .SetPicture(AvatarImage.ReadShared(picture.Payload[AvatarTag.Length..].ToArray()));
                    continue;
                }

                if (message is ChatMessage { Scope: "private" } secret)
                    ShowChat(secret.SenderPeerId, secret.Message, secret.SenderPeerId);
                else if (message is PeerJoined arrived)
                {
                    await AnnounceAsync(source, [arrived.PeerId]);
                    _ = LogArrivalAsync(source, arrived);
                }
                else if (message is ChatMessage said)
                    ShowChat(said.SenderPeerId, said.Message, null);
                else
                    Log(Describe(message));
                if (message is Kicked or RoomClosed)
                    Noticed?.Invoke(Describe(message));
                Refresh();
            }
        }
        catch (RelayClosedException error) when (client == source)
        {
            Log(error.Message);
            if (error.CanReconnect)
            {
                reconnectToken = source.State.ReconnectToken;
                Log("Có thể bấm Reconnect để lấy lại chỗ.");
                Noticed?.Invoke("Mất kết nối phòng. Bấm Reconnect để lấy lại chỗ.");
            }
            else if (IsRejoinable(source.State.ReconnectToken))
            {
                SetSeat(null);
            }
        }
        catch (Exception error)
        {
            if (client == source)
                Log(Ui.Describe(error));
        }

        if (client == source)
        {
            client = null;
            Refresh();
            if (reconnectToken is null && !IsRejoinable(source.State.ReconnectToken))
                Ended?.Invoke();
            await source.DisposeAsync();
        }
    }

    private string Describe(RelayEvent message) => message switch
    {
        GameMessage game => $"Byte từ {PeerName(game.SenderPeerId)} ({game.Kind}, {game.Payload.Length} byte): " +
                            Encoding.UTF8.GetString(game.Payload.Span),
        PeerLeft left => $"{PeerName(left.PeerId)} rời ({left.Reason}).",
        MasterAssigned assigned => $"{PeerName(assigned.MasterPeerId)} làm chủ phòng ({assigned.Reason}).",
        MasterChanged changed =>
            $"Chủ phòng chuyển từ {PeerName(changed.OldMasterPeerId)} sang {PeerName(changed.MasterPeerId)} ({changed.Reason}).",
        RoomClosed closed => $"Phòng đã đóng ({closed.Reason}).",
        Kicked kicked => $"Bạn bị kick ({kicked.Reason}).",
        RoomLockChanged locked => locked.Locked ? "Phòng đã khoá." : "Phòng đã mở khoá.",
        MatchStarted started => $"Trận bắt đầu lúc {started.StartedAt.LocalDateTime:HH:mm:ss}.",
        InviteCodeChanged => "Mã mời đã đổi.",
        UserDataChanged data => $"user_data của {data.PlayerId}: {data.ErrorCode ?? data.UserData?.GetRawText()}",
        RelayProtocolError error => $"Lỗi {error.Action}: {error.ErrorCode} {error.ErrorMessage}",
        _ => message.GetType().Name
    };

    private void Refresh()
    {
        if (client?.State is { Stage: RoomStage.InMatch } state && options is not null)
            SetSeat(new RejoinSeat(options.Endpoint, options.MaxPacketSizeBytes, state.ReconnectToken));
        ShowRoom();
        Changed?.Invoke();
    }

    private void ShowRoom()
    {
        foreach (var (peer, avatar) in avatars)
            avatar.Rename(PeerName(peer));
        var selected = SelectedPeers();
        PlayerList.Items.Clear();
        Ui.Show(ReconnectButton, client is null);
        Ui.Show(DisconnectButton, client is not null);
        if (client?.State is not { } state)
        {
            ShowRecipients(null);
            StatusText.Text = "Mất kết nối phòng, chỗ đang được giữ.";
            InvitePanel.Visibility = MasterPanel.Visibility = UserDataPanel.Visibility = Visibility.Collapsed;
            return;
        }

        foreach (var player in state.Players.OrderBy(player => player.PeerId))
        {
            var item = new ListBoxItem { Tag = player, Content = Row(player, state) };
            PlayerList.Items.Add(item);
            item.IsSelected = selected.Contains(player.PeerId);
        }

        ShowRecipients(state);
        PlayersTab.Header = $"Người chơi ({state.Players.Count})";

        StatusText.Text = $"Phòng {state.RoomId} ({state.RoomType}, {state.Stage}) · bạn là {PeerName(state.PeerId)} · " +
                          $"chủ phòng: {(state.MasterPeerId is { } master ? PeerName(master) : "chưa có")}{(state.Locked ? " · đã khoá" : "")}";
        InviteBox.Text = state.InviteCode ?? "";
        LeaveButton.Content = state.Stage == RoomStage.InMatch ? "Rời trận" : "Rời phòng";
        Ui.Show(InvitePanel, !string.IsNullOrEmpty(state.InviteCode));
        Ui.Show(MasterPanel, state.IsMaster);
        var startable = state.RoomType == RoomType.Direct && state.Stage == RoomStage.WaitingForPlayers;
        Ui.Show(StartButton, startable);
        Ui.Show(RotateButton, startable);
        Ui.Show(UserDataPanel, state.IsMaster && state.RoomType == RoomType.Matchmaking);
    }

    private StackPanel Row(RoomPlayer player, RoomState state)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(2) };
        row.Children.Add(new ContentControl
        {
            Style = (Style)FindResource("Avatar"), Width = 24, Height = 24, Content = Avatar(player.PeerId)
        });
        row.Children.Add(new TextBlock
        {
            Text = Describe(player, state), Margin = new Thickness(8, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center
        });
        return row;
    }

    private string Describe(RoomPlayer player, RoomState state) =>
        PeerName(player.PeerId) +
        (player.PeerId == state.PeerId ? " (bạn)" : "") +
        (player.PeerId == state.MasterPeerId ? " ★" : "") +
        (player.Team is { } team ? $" · đội {team}" : "") +
        (player.Connected ? "" : " · mất kết nối");

    #endregion

    #region Connection

    private async void Ping(object sender, RoutedEventArgs e) => await RunAsync(async () =>
        Log($"Ping: {(await Client.PingAsync()).TotalMilliseconds:F0} ms"));

    private async void Disconnect(object sender, RoutedEventArgs e) => await RunAsync(async () =>
    {
        var dropped = Client;
        reconnectToken = dropped.State.ReconnectToken;
        client = null;
        Refresh();
        await dropped.DisposeAsync();
        Log("Đã ngắt kết nối, server giữ chỗ trong thời gian ân hạn.");
    });

    private async void Reconnect(object sender, RoutedEventArgs e) => await RunAsync(async () =>
    {
        if (client is not null || options is null || reconnectToken is null)
            throw new InvalidOperationException("Không có chỗ nào đang chờ reconnect.");
        var joined = await RelayClient.ReconnectAsync(options, reconnectToken);
        await AttachAsync(joined, options);
    });

    private async void Leave(object sender, RoutedEventArgs e) => await RunAsync(async () =>
    {
        var kept = IsRejoinable(client?.State.ReconnectToken ?? reconnectToken);
        await LeaveAsync();
        if (!kept)
            Ended?.Invoke();
    });

    #endregion

    #region Master actions

    private async void StartMatch(object sender, RoutedEventArgs e) =>
        await RunAsync(() => Client.StartMatchAsync());

    private async void LockRoom(object sender, RoutedEventArgs e) =>
        await RunAsync(() => Client.LockRoomAsync());

    private async void UnlockRoom(object sender, RoutedEventArgs e) =>
        await RunAsync(() => Client.UnlockRoomAsync());

    private async void CloseRoom(object sender, RoutedEventArgs e) =>
        await RunAsync(() => Client.CloseRoomAsync());

    private async void Kick(object sender, RoutedEventArgs e) =>
        await RunAsync(() => Client.KickAsync(SelectedPeer()));

    private async void RotateInvite(object sender, RoutedEventArgs e) => await RunAsync(async () =>
    {
        await Client.RotateInviteCodeAsync();
        Refresh();
    });

    private async void UpdateUserData(object sender, RoutedEventArgs e) => await RunAsync(async () =>
    {
        var playerId = (PlayerList.SelectedItem as ListBoxItem)?.Tag is RoomPlayer { PlayerId: { } id }
            ? id
            : throw new InvalidOperationException("Chọn một người chơi có player_id.");
        var data = Ui.Json(UserDataBox) ?? throw new InvalidOperationException("Nhập user_data.");
        await Client.UpdateUserDataAsync(playerId, data);
        Log("Đã cập nhật user_data.");
    });

    #endregion

    #region Names and avatars

    /// <summary>The announced name of a peer. The id is added when two players use the same name.</summary>
    private string PeerName(ushort peer)
    {
        if (!names.TryGetValue(peer, out var name))
        {
            if (peer != client?.State.PeerId || MyName() is not { Length: > 0 } own)
                return $"Peer {peer}";
            name = Clean(own);
        }

        var taken = names.Any(other => other.Key != peer && other.Value == name);
        return taken ? $"{name} (#{peer})" : name;
    }

    // A name comes from another player: bounded, on one line, and never taken as proof of who they are.
    private static string Clean(string name)
    {
        var clean = new string([.. name.Where(letter => !char.IsControl(letter))]).Trim();
        return clean.Length > NameLimit ? clean[..NameLimit] : clean;
    }

    private void Learn(ushort peer, ReadOnlySpan<byte> payload)
    {
        if (Clean(Encoding.UTF8.GetString(payload)) is { Length: > 0 } name)
            names[peer] = name;
    }

    private PeerAvatar Avatar(ushort peer)
    {
        if (!avatars.TryGetValue(peer, out var avatar))
            avatars[peer] = avatar = new PeerAvatar(PeerName(peer));
        return avatar;
    }

    private async Task AnnounceAsync(RelayClient source, IReadOnlyList<ushort> peers)
    {
        var name = Clean(MyName());
        if (name.Length == 0)
            return;
        byte[] payload = [.. NameTag, .. Encoding.UTF8.GetBytes(name)];
        // Sent even when empty: a player who came back may have removed the avatar.
        byte[] picture = [.. AvatarTag, .. AvatarImage.Shrink(MyAvatar()) ?? []];
        if (picture.Length + FrameHeader > options?.MaxPacketSizeBytes)
            picture = AvatarTag;
        foreach (var peer in peers.Where(peer => peer != source.State.PeerId))
        {
            try
            {
                await source.SendPrivateAsync(peer, payload);
                await source.SendPrivateAsync(peer, picture);
            }
            catch (Exception error)
            {
                Log($"Không gửi được tên và avatar. {Ui.Describe(error)}");
            }
        }
    }

    // The newcomer's name arrives just after the join, so the line waits for it.
    private async Task LogArrivalAsync(RelayClient source, PeerJoined arrived)
    {
        await Task.Delay(TimeSpan.FromSeconds(1));
        if (client == source)
            Log($"{PeerName(arrived.PeerId)} vào ({arrived.Reason}).");
    }

    #endregion

    #region Chat

    private void ChatKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
            SendChat(sender, e);
    }

    private async void SendChat(object sender, RoutedEventArgs e) => await RunAsync(async () =>
    {
        if (Ui.Optional(ChatBox) is not { } text)
            return;
        // The server does not send your own message back.
        if (Recipient is { } peer)
        {
            await Client.SendPrivateChatAsync(peer, text);
            ShowChat(null, text, peer);
        }
        else
        {
            await Client.SendChatAsync(text);
            ShowChat(null, text, null);
        }

        ChatBox.Clear();
    });

    /// <summary>Adds a message; <paramref name="sender"/> is <c>null</c> for this player's own.</summary>
    private void ShowChat(ushort? sender, string text, ushort? privatePeer)
    {
        var mine = sender is null;
        if ((sender ?? client?.State.PeerId) is not { } from)
            return;
        var receiver = mine && privatePeer is { } to ? Avatar(to) : null;
        var entry = new ChatEntry(Avatar(from), text, mine, privatePeer, receiver, chat.LastOrDefault());
        chat.Add(entry);
        while (chat.Count > ChatLimit)
            chat.RemoveAt(0);
        ChatList.ScrollIntoView(entry);
        MarkUnread();
    }

    private void MarkUnread()
    {
        if (Tabs.SelectedItem != ChatTab)
            ChatTab.Header = "Chat •";
    }

    private void TabChanged(object sender, SelectionChangedEventArgs e)
    {
        // Lists and boxes inside a tab raise the same event.
        if (e.OriginalSource == Tabs && Tabs.SelectedItem == ChatTab)
            ChatTab.Header = "Chat";
    }

    /// <summary>The peer the next message goes to, or <c>null</c> for everyone.</summary>
    private ushort? Recipient => (RecipientBox.SelectedItem as ComboBoxItem)?.Tag as ushort?;

    // Rebuilt only when the players change, so an open list does not close on every event.
    private void ShowRecipients(RoomState? state)
    {
        var peers = state?.Players.Where(player => player.PeerId != state.PeerId)
            .Select(player => player.PeerId).Order().ToList() ?? [];
        var labels = peers.Select(peer => $"Riêng: {PeerName(peer)}").ToList();
        if (RecipientBox.Items.Count > 0 &&
            labels.SequenceEqual(RecipientBox.Items.Cast<ComboBoxItem>().Skip(1).Select(item => (string)item.Content)))
            return;

        var chosen = Recipient;
        RecipientBox.Items.Clear();
        RecipientBox.Items.Add(new ComboBoxItem { Content = "Mọi người" });
        foreach (var (peer, label) in peers.Zip(labels))
            RecipientBox.Items.Add(new ComboBoxItem { Tag = peer, Content = label });
        RecipientBox.SelectedIndex = chosen is { } kept ? peers.IndexOf(kept) + 1 : 0;
        if (state is not null && chosen is { } gone && !peers.Contains(gone))
            Noticed?.Invoke($"{PeerName(gone)} đã rời, tin tiếp theo sẽ gửi cho mọi người.");
    }

    private void ChooseRecipient(ushort peer)
    {
        if (RecipientBox.Items.Cast<ComboBoxItem>().FirstOrDefault(item => peer.Equals(item.Tag)) is not { } found)
            return;
        RecipientBox.SelectedItem = found;
        Tabs.SelectedItem = ChatTab;
        // The box can take focus only once the tab is on screen.
        Dispatcher.BeginInvoke(() => ChatBox.Focus(), DispatcherPriority.Input);
    }

    private void PlayerDoubleClicked(object sender, MouseButtonEventArgs e)
    {
        if (ItemsControl.ContainerFromElement(PlayerList, (DependencyObject)e.OriginalSource) is not null &&
            (PlayerList.SelectedItem as ListBoxItem)?.Tag is RoomPlayer player)
            ChooseRecipient(player.PeerId);
    }

    private void ChatDoubleClicked(object sender, MouseButtonEventArgs e)
    {
        if (ItemsControl.ContainerFromElement(ChatList, (DependencyObject)e.OriginalSource)
            is ListBoxItem { DataContext: ChatEntry { PrivatePeer: { } peer } })
            ChooseRecipient(peer);
    }

    #endregion

    #region Game bytes

    private async void SendToMaster(object sender, RoutedEventArgs e) =>
        await SendBytesAsync("to master", payload => Client.SendToMasterAsync(payload));

    private async void SendToPeer(object sender, RoutedEventArgs e) =>
        await SendBytesAsync("to peer", payload => Client.SendToPeerAsync(SelectedPeer(), payload));

    private async void Broadcast(object sender, RoutedEventArgs e) =>
        await SendBytesAsync("broadcast", payload => Client.BroadcastAsync(payload));

    private async void Multicast(object sender, RoutedEventArgs e) =>
        await SendBytesAsync("multicast", payload => Client.MulticastAsync(SelectedPeers(), payload));

    private async void SendPrivateBytes(object sender, RoutedEventArgs e) =>
        await SendBytesAsync("private", payload => Client.SendPrivateAsync(SelectedPeer(), payload));

    private Task SendBytesAsync(string kind, Func<byte[], Task> send) => RunAsync(async () =>
    {
        var payload = Encoding.UTF8.GetBytes(BytesBox.Text);
        await send(payload);
        Log($"Đã gửi {payload.Length} byte ({kind}).");
    });

    private List<ushort> SelectedPeers() =>
        [.. PlayerList.SelectedItems.Cast<ListBoxItem>().Select(item => ((RoomPlayer)item.Tag).PeerId)];

    private ushort SelectedPeer() =>
        SelectedPeers() is [var peer] ? peer : throw new InvalidOperationException("Chọn đúng một người chơi.");

    #endregion
}
