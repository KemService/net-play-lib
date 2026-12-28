namespace NetPlayLib.GameRelay;

/// <summary>The connection ended without the app asking for it.</summary>
public sealed class RelayClosedException : IOException
{
    #region Fields

    /// <summary>The close code, or <c>null</c> for a network failure.</summary>
    public int? CloseCode { get; }

    /// <summary>Whether the seat may still be reserved, so that reconnecting is worth trying.</summary>
    public bool CanReconnect { get; }

    #endregion

    #region Constructors

    internal RelayClosedException(int? closeCode, bool canReconnect, Exception? inner = null)
        : base(closeCode is { } code ? $"The relay connection closed ({code})." : "The relay connection was lost.", inner)
    {
        CloseCode = closeCode;
        CanReconnect = canReconnect;
    }

    #endregion
}
