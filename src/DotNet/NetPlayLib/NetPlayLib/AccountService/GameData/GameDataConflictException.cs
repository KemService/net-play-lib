namespace NetPlayLib.AccountService.GameData;

public sealed class GameDataConflictException : ApiException
{
    internal GameDataConflictException(ApiException error, GameDataSnapshot current)
        : base(error.StatusCode, error.ErrorCode, error.Message, error.ErrorData) => Current = current;

    public GameDataSnapshot Current { get; }
}

