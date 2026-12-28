namespace NetPlayLib.GameRelay.Protocol;

internal static class RelayCloseCode
{
    #region Fields

    internal const ushort Normal = 1000;
    internal const ushort GoingAway = 1001;
    internal const ushort Kicked = 4000;

    #endregion
}
