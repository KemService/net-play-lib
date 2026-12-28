using NetPlayLib.GameMatchMaking.Connection;

namespace NetPlayLib.GameMatchMaking.Team;

public sealed partial class TeamMatchClient
{
    private readonly MatchmakingConnection connection;

    internal TeamMatchClient(MatchmakingConnection connection) => this.connection = connection;
}
