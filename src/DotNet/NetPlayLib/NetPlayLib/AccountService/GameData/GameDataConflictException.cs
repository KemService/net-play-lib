namespace NetPlayLib.AccountService.GameData;

public sealed class GameDataConflictException : AccountException
{
    #region Fields

    public GameDataSnapshot Current { get; }

    #endregion

    #region Constructors

    internal GameDataConflictException(AccountException error, GameDataSnapshot current)
        : base(error.StatusCode, error.ErrorCode, error.Message, error.ErrorData) => Current = current;

    #endregion
}

