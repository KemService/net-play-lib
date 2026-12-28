using NetPlayLib.GameMatchMaking.Connection;

namespace NetPlayLib.GameMatchMaking.Team;

public sealed partial class TeamMatchClient
{
    #region Fields

    private readonly MatchmakingConnection connection;

    #endregion

    #region Constructors

    internal TeamMatchClient(MatchmakingConnection connection) => this.connection = connection;

    #endregion
}
