using System.Net;
using System.Text.Json;
using AccountSession = NetPlayLib.AccountService.Session.Session;

namespace NetPlayLib.AccountService.GameData;

public sealed class GameDataClient
{
    private readonly AccountSession session;

    internal GameDataClient(AccountSession session) => this.session = session;

    public async Task<GameDataSnapshot> GetAsync(string gameCode, CancellationToken cancellationToken = default)
    {
        var response = await session.SendAsync(HttpMethod.Post, "api/v1/me/data/read",
            new { gameCode }, cancellationToken).ConfigureAwait(false);
        return Client.Read<GameDataSnapshot>(response);
    }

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
            return Client.Read<GameDataSnapshot>(response);
        }
        catch (ApiException error) when (error.StatusCode == HttpStatusCode.Conflict && error.ErrorCode == "DATA_CONFLICT")
        {
            throw new GameDataConflictException(error, Client.Read<GameDataSnapshot>(error.ErrorData));
        }
    }
}

