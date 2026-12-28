using System.Net;
using Newtonsoft.Json.Linq;
using NetPlayLib.AccountService.Session;

namespace NetPlayLib.AccountService.GameData;

/// <summary>
/// The signed-in player's saved data per game. Get it from <see cref="User.GameData"/>.
/// </summary>
public sealed partial class GameDataClient
{
    #region Fields

    private readonly AccountSession session;

    #endregion

    #region Constructors

    internal GameDataClient(AccountSession session) => this.session = session;

    #endregion

    #region Game data

    /// <inheritdoc cref="GetAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public GameDataSnapshot Get(string gameCode) =>
        Task.Run(() => GetAsync(gameCode)).GetAwaiter().GetResult();

    /// <summary>
    /// Reads the player's data for a game.
    /// </summary>
    /// <param name="gameCode">The game code.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The data and its version.</returns>
    /// <exception cref="AccountException">The server rejected the request, or sign-in is required again (<c>INVALID_TOKEN</c>). Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="Newtonsoft.Json.JsonException">The response could not be read.</exception>
    public async Task<GameDataSnapshot> GetAsync(string gameCode, CancellationToken cancellationToken = default)
    {
        var response = await session.SendAsync(HttpMethod.Post, "api/v1/me/data/read",
            new { gameCode }, cancellationToken).ConfigureAwait(false);
        return AccountClient.Read<GameDataSnapshot>(response);
    }

    /// <inheritdoc cref="SaveAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public GameDataSnapshot Save(string gameCode, JToken userData, long expectedVersion) =>
        Task.Run(() => SaveAsync(gameCode, userData, expectedVersion)).GetAwaiter().GetResult();

    /// <summary>
    /// Replaces the player's data for a game, if nobody else saved since <paramref name="expectedVersion"/>.
    /// </summary>
    /// <param name="gameCode">The game code.</param>
    /// <param name="userData">The whole new data. Must be a JSON object.</param>
    /// <param name="expectedVersion">The <see cref="GameDataSnapshot.Version"/> the change is based on.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The saved data with its new version.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="userData"/> is not a JSON object.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="expectedVersion"/> is negative.</exception>
    /// <exception cref="GameDataConflictException">The data changed on the server. <see cref="GameDataConflictException.Current"/> holds the latest copy.</exception>
    /// <exception cref="AccountException">The server rejected the request, or sign-in is required again (<c>INVALID_TOKEN</c>). Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="Newtonsoft.Json.JsonException">The response could not be read.</exception>
    public async Task<GameDataSnapshot> SaveAsync(
        string gameCode, JToken userData, long expectedVersion, CancellationToken cancellationToken = default)
    {
        if (userData?.Type != JTokenType.Object)
            throw new ArgumentException("Game data must be a JSON object.", nameof(userData));
        if (expectedVersion < 0)
            throw new ArgumentOutOfRangeException(nameof(expectedVersion));

        try
        {
            var response = await session.SendAsync(HttpMethod.Put, "api/v1/me/data",
                new { gameCode, userData, version = expectedVersion }, cancellationToken).ConfigureAwait(false);
            return AccountClient.Read<GameDataSnapshot>(response);
        }
        catch (AccountException error) when (error.StatusCode == HttpStatusCode.Conflict && error.ErrorCode == "DATA_CONFLICT")
        {
            throw new GameDataConflictException(error, AccountClient.Read<GameDataSnapshot>(error.ErrorData));
        }
    }

    #endregion
}

