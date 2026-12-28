using NetPlayLib.GameMatchMaking.Connection;

namespace NetPlayLib.GameMatchMaking.Team;

/// <summary>
/// Team Match commands. Get it from <see cref="MatchmakingClient.Team"/>. The team state arrives as <see cref="TeamSnapshot"/> events.
/// </summary>
public sealed partial class TeamMatchClient
{
    #region Fields

    private readonly MatchmakingConnection connection;

    #endregion

    #region Constructors

    internal TeamMatchClient(MatchmakingConnection connection) => this.connection = connection;

    #endregion
}
