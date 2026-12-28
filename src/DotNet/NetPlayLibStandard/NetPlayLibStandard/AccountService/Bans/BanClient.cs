using NetPlayLib.AccountService.Session;

namespace NetPlayLib.AccountService.Bans;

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

    /// <summary>Lists the player's active bans, for the account and for every game.</summary>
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

    /// <summary>Checks the account ban and, with a game code, the ban from that game.</summary>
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
