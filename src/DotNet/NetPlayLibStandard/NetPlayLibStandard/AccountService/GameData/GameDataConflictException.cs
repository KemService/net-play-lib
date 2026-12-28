namespace NetPlayLib.AccountService.GameData;

/// <summary>
/// A save was refused because the data on the server is newer (<c>DATA_CONFLICT</c>).
/// </summary>
public sealed class GameDataConflictException : AccountException
{
    #region Fields

    /// <summary>
    /// The data now on the server. Merge your change into it and save again with its version.
    /// </summary>
    public GameDataSnapshot Current { get; }

    #endregion

    #region Constructors

    internal GameDataConflictException(AccountException error, GameDataSnapshot current)
        : base(error.StatusCode, error.ErrorCode, error.Message, error.ErrorData) => Current = current;

    #endregion
}

