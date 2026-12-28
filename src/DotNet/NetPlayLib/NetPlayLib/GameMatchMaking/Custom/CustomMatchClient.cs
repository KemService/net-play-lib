using NetPlayLib.GameMatchMaking.Connection;

namespace NetPlayLib.GameMatchMaking.Custom;

public sealed partial class CustomMatchClient
{
    private readonly MatchmakingConnection connection;

    internal CustomMatchClient(MatchmakingConnection connection) => this.connection = connection;
}
