using System.Net;
using System.Text.Json;
using NetPlayLib.AccountService.Session;

namespace NetPlayLib.AccountService.GameData;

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

    public async Task<GameDataSnapshot> GetAsync(string gameCode, CancellationToken cancellationToken = default)
    {
        var response = await session.SendAsync(HttpMethod.Post, "api/v1/me/data/read",
            new { gameCode }, cancellationToken).ConfigureAwait(false);
        return AccountClient.Read<GameDataSnapshot>(response);
    }

    /// <inheritdoc cref="SaveAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public GameDataSnapshot Save(string gameCode, JsonElement userData, long expectedVersion) =>
        Task.Run(() => SaveAsync(gameCode, userData, expectedVersion)).GetAwaiter().GetResult();

    public async Task<GameDataSnapshot> SaveAsync(
        string gameCode, JsonElement userData, long expectedVersion, CancellationToken cancellationToken = default)
    {
        if (userData.ValueKind != JsonValueKind.Object)
            throw new ArgumentException("Game data must be a JSON object.", nameof(userData));
        ArgumentOutOfRangeException.ThrowIfNegative(expectedVersion);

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

