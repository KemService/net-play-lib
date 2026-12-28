using NetPlayLib.GameMatchMaking.Connection;

namespace NetPlayLib.GameMatchMaking.Custom;

/// <summary>
/// Custom Match commands. Get it from <see cref="MatchmakingClient.Custom"/>. The room state arrives as <see cref="CustomRoomSnapshot"/> events.
/// </summary>
public sealed partial class CustomMatchClient
{
    #region Fields

    private readonly MatchmakingConnection connection;

    #endregion

    #region Constructors

    internal CustomMatchClient(MatchmakingConnection connection) => this.connection = connection;

    #endregion
}
