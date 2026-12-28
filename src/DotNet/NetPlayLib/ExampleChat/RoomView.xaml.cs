using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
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

    #endregion

    #region Constructors

    public RoomView()
    {
        InitializeComponent();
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
        Log($"Đã vào phòng {joined.State.RoomId}, bạn là peer {joined.State.PeerId}.");
        Refresh();
        _ = ReadAsync(joined);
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

    private Task RunAsync(Func<Task> action) => Ui.RunAsync(LogList, action);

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
                Log(Describe(message));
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

    private static string Describe(RelayEvent message) => message switch
    {
        ChatMessage chat => $"Peer {chat.SenderPeerId}{(chat.Scope == "private" ? " (riêng)" : "")}: {chat.Message}",
        GameMessage game => $"Byte từ peer {game.SenderPeerId} ({game.Kind}, {game.Payload.Length} byte): " +
                            Encoding.UTF8.GetString(game.Payload.Span),
        PeerJoined joined => $"Peer {joined.PeerId} vào ({joined.Reason}).",
        PeerLeft left => $"Peer {left.PeerId} rời ({left.Reason}).",
        MasterAssigned assigned => $"Peer {assigned.MasterPeerId} làm chủ phòng ({assigned.Reason}).",
        MasterChanged changed =>
            $"Chủ phòng chuyển từ {changed.OldMasterPeerId} sang {changed.MasterPeerId} ({changed.Reason}).",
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
        var selected = SelectedPeers();
        PlayerList.Items.Clear();
        Ui.Show(ReconnectButton, client is null);
        Ui.Show(DisconnectButton, client is not null);
        if (client?.State is not { } state)
        {
            StatusText.Text = "Mất kết nối phòng, chỗ đang được giữ.";
            InvitePanel.Visibility = MasterPanel.Visibility = UserDataPanel.Visibility = Visibility.Collapsed;
            return;
        }

        foreach (var player in state.Players.OrderBy(player => player.PeerId))
        {
            var item = new ListBoxItem { Tag = player, Content = Describe(player, state) };
            PlayerList.Items.Add(item);
            item.IsSelected = selected.Contains(player.PeerId);
        }

        StatusText.Text = $"Phòng {state.RoomId} ({state.RoomType}, {state.Stage}) · bạn là peer {state.PeerId} · " +
                          $"chủ phòng: {state.MasterPeerId?.ToString() ?? "chưa có"}{(state.Locked ? " · đã khoá" : "")}";
        InviteBox.Text = state.InviteCode ?? "";
        LeaveButton.Content = state.Stage == RoomStage.InMatch ? "Rời trận" : "Rời phòng";
        Ui.Show(InvitePanel, !string.IsNullOrEmpty(state.InviteCode));
        Ui.Show(MasterPanel, state.IsMaster);
        var startable = state.RoomType == RoomType.Direct && state.Stage == RoomStage.WaitingForPlayers;
        Ui.Show(StartButton, startable);
        Ui.Show(RotateButton, startable);
        Ui.Show(UserDataPanel, state.IsMaster && state.RoomType == RoomType.Matchmaking);
    }

    private static string Describe(RoomPlayer player, RoomState state) =>
        $"Peer {player.PeerId}" +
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
        await Client.SendChatAsync(text);
        // The server does not send your own message back.
        Log($"Tôi: {text}");
        ChatBox.Clear();
    });

    private async void SendPrivateChat(object sender, RoutedEventArgs e) => await RunAsync(async () =>
    {
        if (Ui.Optional(ChatBox) is not { } text)
            return;
        var peer = SelectedPeer();
        await Client.SendPrivateChatAsync(peer, text);
        Log($"Tôi → peer {peer}: {text}");
        ChatBox.Clear();
    });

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
