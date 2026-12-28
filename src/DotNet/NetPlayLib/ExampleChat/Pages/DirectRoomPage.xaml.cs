using System.Windows;
using System.Windows.Controls;
using NetPlayLib.GameRelay;
using NetPlayLib.GameRelay.Http;

namespace ExampleChat.Pages;

/// <summary>Creates or joins a relay room without matchmaking.</summary>
public partial class DirectRoomPage : UserControl, IPage
{
    #region Fields

    private readonly ClientState state;
    private bool joining;

    private Uri RelayUrl => new(state.Settings.RelayUrl);

    #endregion

    #region Constructors

    public DirectRoomPage(ClientState state)
    {
        InitializeComponent();
        this.state = state;
    }

    #endregion

    #region View

    // A signed-in player is shown by the account name.
    public void Refresh() => Ui.Show(NamePanel, state.Profile is null);

    private void NameChanged(object sender, TextChangedEventArgs e) => state.TypedName = NameBox.Text;

    #endregion

    #region Discovery

    private async void CheckHealth(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        using var http = new RelayHttpClient(RelayUrl);
        ResultText.Text = await http.IsHealthyAsync() ? "Relay đang chạy." : "Relay không khoẻ.";
    });

    private async void ShowProtocols(object sender, RoutedEventArgs e) => await state.RunAsync(async () =>
    {
        using var http = new RelayHttpClient(RelayUrl);
        var protocols = await http.GetProtocolsAsync();
        ResultText.Text = $"Direct: {protocols.DirectRoomsEnabled}, matchmaking: {protocols.MatchmakingEnabled}, " +
                          $"gói tối đa: {protocols.MaxPacketSizeBytes} byte." +
                          string.Concat(protocols.Protocols.Select(transport =>
                              $"\n{transport.Name}: cổng {transport.Port}{(transport.Secure ? " (TLS)" : "")}"));
    });

    #endregion

    #region Rooms

    private async void CreateRoom(object sender, RoutedEventArgs e) => await JoinAsync(async (http, options) =>
    {
        var room = await http.CreateDirectRoomAsync(Ui.Number(MaxPlayersBox));
        return await RelayClient.JoinDirectMasterAsync(options, room.JoinToken);
    });

    private async void JoinRoom(object sender, RoutedEventArgs e) => await JoinAsync((_, options) =>
        RelayClient.JoinDirectGuestAsync(options,
            Ui.Optional(JoinCodeBox) ?? throw new InvalidOperationException("Nhập mã mời.")));

    private async Task JoinAsync(Func<RelayHttpClient, RelayOptions, Task<RelayClient>> join)
    {
        if (joining)
            return;
        joining = true;
        await state.RunAsync(async () =>
        {
            using var http = new RelayHttpClient(RelayUrl);
            var options = await GetOptionsAsync(http);
            await state.RoomView.AttachAsync(await join(http, options), options);
            JoinCodeBox.Clear();
        });
        joining = false;
    }

    private async Task<RelayOptions> GetOptionsAsync(RelayHttpClient http)
    {
        var protocols = await http.GetProtocolsAsync();
        var transport = (string)((ComboBoxItem)TransportBox.SelectedItem).Content;
        var endpoint = transport switch
        {
            "tcp" => protocols.GetTcpEndpoint(RelayUrl.Host),
            "kcp" => protocols.GetKcpEndpoint(RelayUrl.Host),
            _ => protocols.GetWebSocketEndpoint(RelayUrl.Host)
        };
        return new RelayOptions(endpoint ?? throw new InvalidOperationException($"Relay không bật {transport}."))
        {
            MaxPacketSizeBytes = protocols.MaxPacketSizeBytes
        };
    }

    #endregion
}
