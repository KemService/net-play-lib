using NetPlayLib.AccountService.Session;

namespace NetPlayLib.AccountService.Games;

/// <summary>
/// The game catalog and the games the player has played. Get it from <see cref="User.Games"/>.
/// </summary>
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

    /// <summary>
    /// Lists the games.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="AccountException">The server rejected the request, or sign-in is required again (<c>INVALID_TOKEN</c>). Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="System.Text.Json.JsonException">The response could not be read.</exception>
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

    /// <summary>
    /// Lists the games the player has saved data for.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="AccountException">The server rejected the request, or sign-in is required again (<c>INVALID_TOKEN</c>). Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="System.Text.Json.JsonException">The response could not be read.</exception>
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

    /// <summary>
    /// Checks whether the player has played one game.
    /// </summary>
    /// <param name="gameCode">The game code.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="AccountException">The server rejected the request, or sign-in is required again (<c>INVALID_TOKEN</c>). Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="System.Text.Json.JsonException">The response could not be read.</exception>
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
