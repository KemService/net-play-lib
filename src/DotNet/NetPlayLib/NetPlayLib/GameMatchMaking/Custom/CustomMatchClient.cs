using NetPlayLib.GameMatchMaking.Connection;

namespace NetPlayLib.GameMatchMaking.Custom;

public sealed partial class CustomMatchClient
{
    #region Fields

    private readonly MatchmakingConnection connection;

    #endregion

    #region Constructors

    internal CustomMatchClient(MatchmakingConnection connection) => this.connection = connection;

    #endregion
}
