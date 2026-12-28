using NetPlayLib.AccountService.Session;

namespace NetPlayLib.AccountService.Bans;

/// <summary>
/// Bans of the signed-in account. Get it from <see cref="User.Bans"/>.
/// </summary>
public sealed partial class BanClient
{
    #region Fields

    private readonly AccountSession session;

    #endregion

    #region Constructors

    internal BanClient(AccountSession session) => this.session = session;

    #endregion

    #region Bans

    /// <inheritdoc cref="ListAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public BanList List() =>
        Task.Run(() => ListAsync()).GetAwaiter().GetResult();

    /// <summary>
    /// Lists the account ban and game bans that are in effect.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="AccountException">The server rejected the request, or sign-in is required again (<c>INVALID_TOKEN</c>). Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="System.Text.Json.JsonException">The response could not be read.</exception>
    public async Task<BanList> ListAsync(CancellationToken cancellationToken = default)
    {
        var response = await session.SendAsync(HttpMethod.Get, "api/v1/me/bans", null, cancellationToken)
            .ConfigureAwait(false);
        return AccountClient.Read<BanList>(response);
    }

    /// <inheritdoc cref="GetStatusAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public BanStatus GetStatus(string? gameCode = null) =>
        Task.Run(() => GetStatusAsync(gameCode)).GetAwaiter().GetResult();

    /// <summary>
    /// Checks whether the account is banned.
    /// </summary>
    /// <param name="gameCode">The game to check, or null to check only the account.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>Whether there is a ban, and which.</returns>
    /// <exception cref="AccountException">The server rejected the request, or sign-in is required again (<c>INVALID_TOKEN</c>). Match on <see cref="AccountException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The server could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the HTTP client timed out.</exception>
    /// <exception cref="System.Text.Json.JsonException">The response could not be read.</exception>
    public async Task<BanStatus> GetStatusAsync(string? gameCode = null,
        CancellationToken cancellationToken = default)
    {
        object body = gameCode is null ? new { } : new { gameCode };
        var response = await session.SendAsync(HttpMethod.Post, "api/v1/me/ban/read", body, cancellationToken)
            .ConfigureAwait(false);
        return AccountClient.Read<BanStatus>(response);
    }

    #endregion
}
