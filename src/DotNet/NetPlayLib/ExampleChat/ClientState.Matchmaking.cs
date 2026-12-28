using NetPlayLib.AccountService.Bans;
using NetPlayLib.GameMatchMaking;
using NetPlayLib.GameMatchMaking.Custom;
using NetPlayLib.GameMatchMaking.Solo;
using NetPlayLib.GameMatchMaking.Team;
using NetPlayLib.GameRelay;
using NetPlayLib.GameRelay.Http;

namespace ExampleChat;

public sealed partial class ClientState
{
    #region Fields

    private bool connecting;

    public MatchmakingClient? Matchmaking { get; private set; }
    public TeamSnapshot? Team { get; private set; }
    public CustomRoomSnapshot? CustomRoom { get; private set; }
    public MatchQueued? Queued { get; private set; }
    public string? TeamCode { get; private set; }
    public string? RoomCode { get; private set; }

    public IReadOnlyList<MatchmakingGame> Games { get; private set; } = [];
    public IReadOnlyList<MatchmakingMode> SoloModes { get; private set; } = [];
    public IReadOnlyList<MatchmakingMode> TeamModes { get; private set; } = [];
    public IReadOnlyList<MatchmakingMode> CustomModes { get; private set; } = [];
    public IReadOnlyList<CustomRoomSummary> PublicRooms { get; private set; } = [];
    public BanStatus? Ban { get; private set; }

    public MatchmakingClient Connected =>
        Matchmaking ?? throw new InvalidOperationException("Chưa kết nối matchmaking.");

    public string GameCode => Games.Any(game => game.GameCode == Settings.GameCode)
        ? Settings.GameCode
        : throw new InvalidOperationException("Chọn một game.");

    public string? Region => string.IsNullOrEmpty(Settings.Region) ? null : Settings.Region;

    public bool ReadyCheck => Team?.State == "ready" || CustomRoom?.State == "ready";

    public bool Searching => Queued is not null || Team?.Searching == true || CustomRoom?.State == "starting";

    #endregion

    #region Connection

    /// <summary>Connects with the signed-in account, or anonymously when nobody is signed in.</summary>
    public async Task ConnectAsync()
    {
        if (connecting)
            return;
        connecting = true;
        try
        {
            await DisconnectAsync();
            var options = new MatchmakingOptions(new Uri(Settings.MatchmakingUrl));
            var connected = User is null
                ? await MatchmakingClient.ConnectAnonymouslyAsync(options)
                : await User.ConnectMatchmakingAsync(options);
            Matchmaking = connected;
            Log("Đã kết nối matchmaking.");
            _ = ReadAsync(connected);
            await LoadLobbyAsync();
        }
        finally
        {
            connecting = false;
        }
    }

    public async Task DisconnectAsync()
    {
        if (Matchmaking is not { } closing)
            return;
        ForgetMatchmaking();
        await closing.DisposeAsync();
        Log("Đã ngắt matchmaking.");
    }

    // The server drops the queue, team and room when the connection closes.
    private void ForgetMatchmaking()
    {
        Matchmaking = null;
        Team = null;
        CustomRoom = null;
        Queued = null;
        TeamCode = null;
        RoomCode = null;
        PublicRooms = [];
        Notify();
    }

    #endregion

    #region Lobby

    /// <summary>Loads the games, then the modes and ban status of the chosen one.</summary>
    public async Task LoadLobbyAsync()
    {
        Games = await Connected.ListGamesAsync();
        var code = Games.FirstOrDefault(game => game.GameCode == Settings.GameCode)?.GameCode
                   ?? Games.FirstOrDefault()?.GameCode;
        if (code is null)
            Alert("Server chưa bật game nào.");
        else
            await SelectGameAsync(code);
    }

    public async Task SelectGameAsync(string gameCode)
    {
        Settings.GameCode = gameCode;
        Settings.Save();
        SoloModes = TeamModes = CustomModes = [];
        PublicRooms = [];
        Ban = null;
        Notify();
        SoloModes = await Connected.Solo.ListModesAsync(gameCode);
        TeamModes = await Connected.Team.ListModesAsync(gameCode);
        CustomModes = await Connected.Custom.ListModesAsync(gameCode);
        if (User is not null)
            Ban = await User.Bans.GetStatusAsync(gameCode);
        Notify();
    }

    public async Task LoadPublicRoomsAsync()
    {
        var rooms = await Connected.Custom.ListPublicRoomsAsync(GameCode);
        PublicRooms = rooms.Items;
        Log($"Có {rooms.Total} phòng public.");
    }

    #endregion

    #region Events

    private async Task ReadAsync(MatchmakingClient source)
    {
        try
        {
            await foreach (var message in source.ReadEventsAsync())
            {
                if (Matchmaking != source)
                    return;
                await RunAsync(() => HandleAsync(message));
            }
        }
        catch (Exception error)
        {
            if (Matchmaking == source)
                Alert($"Mất kết nối matchmaking. {Ui.Describe(error)}");
        }

        if (Matchmaking == source)
        {
            ForgetMatchmaking();
            await source.DisposeAsync();
        }
    }

    private async Task HandleAsync(MatchmakingEvent message)
    {
        switch (message)
        {
            case MatchQueued queued:
                Queued = queued;
                Log($"Đang tìm trận {queued.Mode} ({queued.Region}).");
                break;
            case MatchCanceled canceled:
                Queued = null;
                Log($"Đã huỷ tìm trận ({canceled.Reason}).");
                break;
            case MatchFailed failed:
                Queued = null;
                Alert($"Tìm trận thất bại: {failed.ErrorCode} {failed.ErrorMessage}");
                break;
            case TeamSnapshot team:
                Team = team;
                if (team.InviteCode is { Length: > 0 } teamCode)
                    TeamCode = teamCode;
                if (team.State == "waiting")
                    Queued = null;
                if (team.StartError is { Length: > 0 } startError)
                    Alert($"Đội không tìm trận được: {startError}");
                if (team.State == "ready")
                    Page = AppPage.Team;
                break;
            case TeamInvite invite:
                TeamCode = invite.InviteCode;
                break;
            case TeamLeft left:
                Team = null;
                TeamCode = null;
                Queued = null;
                Log($"Đã rời đội. {left.Reason}");
                break;
            case CustomRoomSnapshot room:
                if (CustomRoom is { } previous && previous.CustomMatchId != room.CustomMatchId)
                    RoomCode = null;
                CustomRoom = room;
                if (room.State == "ready")
                    Page = AppPage.Custom;
                break;
            case CustomRoomInvite invite:
                RoomCode = invite.InviteCode;
                break;
            case CustomRoomLeft left:
                CustomRoom = null;
                RoomCode = null;
                Log($"Đã rời phòng custom ({left.Reason}).");
                break;
            case CustomMatchStartFailed failed:
                Alert($"Không bắt đầu được: {failed.ErrorCode} {failed.ErrorMessage}");
                break;
            case MatchmakingProtocolError error:
                Alert($"Lỗi {error.Action}: {error.ErrorCode} {error.ErrorMessage}");
                break;
            case MatchFound match:
                Queued = null;
                await JoinMatchAsync(match);
                break;
            default:
                Log(message.GetType().Name);
                break;
        }
    }

    #endregion

    #region Match

    private async Task JoinMatchAsync(MatchFound match)
    {
        Log($"Tìm được trận {match.MatchId}: đội {match.Team}, {match.Players.Count} người. Đang vào...");
        var options = await GetMatchOptionsAsync(match);
        Log($"Vào trận bằng {options.Endpoint.Scheme}.");
        await RoomView.LeaveAsync();
        await RoomView.AttachAsync(await RelayClient.JoinMatchAsync(options, match.JoinToken), options);
    }

    /// <summary>The chosen transport, or WebSocket when it cannot be used, so that the match is not missed.</summary>
    private async Task<RelayOptions> GetMatchOptionsAsync(MatchFound match)
    {
        var scheme = Settings.SecureRelay ? "wss" : "ws";
        var webSocket = new RelayOptions(new UriBuilder(scheme, match.ServerHost, match.ServerPort, "/ws").Uri);
        var transport = Settings.MatchTransport;
        if (transport is not ("tcp" or "kcp"))
            return webSocket;

        // The match only names the WebSocket port. The other ports come from the configured relay, so this is right
        // only when the match runs on that relay or on one that uses the same ports.
        using var http = new RelayHttpClient(new Uri(Settings.RelayUrl));
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        var result = await http.TryGetProtocolsAsync(timeout.Token);
        if (result.Value is not { } protocols)
        {
            Log($"Không hỏi được relay về {transport}, dùng {scheme}: {result.ErrorMessage}");
            return webSocket;
        }

        var endpoint = transport == "tcp"
            ? protocols.GetTcpEndpoint(match.ServerHost)
            : protocols.GetKcpEndpoint(match.ServerHost);
        if (endpoint is null)
        {
            Log($"Relay không bật {transport}, dùng {scheme}.");
            return webSocket;
        }
        if (Settings.SecureRelay && endpoint.Scheme != "tcps")
        {
            Log($"{transport} không mã hoá, dùng {scheme}.");
            return webSocket;
        }
        return new RelayOptions(endpoint) { MaxPacketSizeBytes = protocols.MaxPacketSizeBytes };
    }

    /// <summary>After the relay seat is gone, tells matchmaking that the player is back.</summary>
    private async Task ReturnAfterRoomAsync()
    {
        if (Matchmaking is not { } connected)
            return;
        if (Team is { State: "in_match" } team)
            await connected.Team.ReturnAsync(team.GameCode);
        else if (CustomRoom is { State: "in_match" } room)
            await connected.Custom.ReturnAsync(room.GameCode, room.CustomMatchId);
    }

    #endregion
}
