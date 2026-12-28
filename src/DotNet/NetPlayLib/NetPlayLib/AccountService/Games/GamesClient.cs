using NetPlayLib.AccountService.Session;

namespace NetPlayLib.AccountService.Games;

public sealed partial class GamesClient
{
    #region Fields

    private readonly AccountSession session;

    #endregion

    #region Constructors

    internal GamesClient(AccountSession session) => this.session = session;

    #endregion

    #region Games

    /// <inheritdoc cref="ListAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public IReadOnlyList<GameInfo> List() =>
        Task.Run(() => ListAsync()).GetAwaiter().GetResult();

    /// <summary>Lists every game that is switched on.</summary>
    public async Task<IReadOnlyList<GameInfo>> ListAsync(CancellationToken cancellationToken = default)
    {
        var response = await session.SendAsync(HttpMethod.Get, "api/v1/games", null, cancellationToken)
            .ConfigureAwait(false);
        return AccountClient.Read<ItemList<GameInfo>>(response).Items;
    }

    #endregion

    #region Played games

    /// <inheritdoc cref="ListPlayedAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public IReadOnlyList<PlayedGame> ListPlayed() =>
        Task.Run(() => ListPlayedAsync()).GetAwaiter().GetResult();

    /// <summary>Lists the games the player has played, most recently saved first.</summary>
    public async Task<IReadOnlyList<PlayedGame>> ListPlayedAsync(CancellationToken cancellationToken = default)
    {
        var response = await session.SendAsync(HttpMethod.Get, "api/v1/me/games", null, cancellationToken)
            .ConfigureAwait(false);
        return AccountClient.Read<ItemList<PlayedGame>>(response).Items;
    }

    /// <inheritdoc cref="HasPlayedAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public bool HasPlayed(string gameCode) =>
        Task.Run(() => HasPlayedAsync(gameCode)).GetAwaiter().GetResult();

    /// <summary>Tells whether game data has been saved for the player in one game.</summary>
    public async Task<bool> HasPlayedAsync(string gameCode, CancellationToken cancellationToken = default)
    {
        var response = await session.SendAsync(HttpMethod.Post, "api/v1/me/games/read", new { gameCode },
            cancellationToken).ConfigureAwait(false);
        return AccountClient.Read<PlayedResponse>(response).Played;
    }

    #endregion

    #region Nested types

    private sealed record ItemList<T>(IReadOnlyList<T> Items);

    private sealed record PlayedResponse(bool Played);

    #endregion
}
