using NetPlayLib.GameMatchMaking.Protocol;

namespace NetPlayLib.GameMatchMaking.Team;

/// <summary>
/// Team Match commands. Get it from <see cref="MatchmakingClient.Team"/>. The team state arrives as <see cref="TeamSnapshot"/> events.
/// </summary>
public sealed partial class TeamMatchClient
{
    #region Management

    /// <inheritdoc cref="RotateInviteCodeAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void RotateInviteCode(string gameCode) =>
        Task.Run(() => RotateInviteCodeAsync(gameCode)).GetAwaiter().GetResult();

    /// <summary>
    /// Replaces the invite code. The new one arrives as <see cref="TeamInvite"/>.
    /// </summary>
    /// <param name="gameCode">The game code.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="MatchmakingException">The server rejected the command. Match on <see cref="MatchmakingException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="MatchmakingOptions.RequestTimeout"/>, or the server stopped responding.</exception>
    /// <exception cref="System.IO.IOException">The connection is closed.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The network connection failed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>. Canceling during a send closes the connection.</exception>
    public Task RotateInviteCodeAsync(string gameCode,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.RotateTeamMatchCode, new { gameCode }, cancellationToken);

    /// <inheritdoc cref="KickMemberAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public void KickMember(string gameCode, string memberId) =>
        Task.Run(() => KickMemberAsync(gameCode, memberId)).GetAwaiter().GetResult();

    /// <summary>
    /// Removes a member from the team.
    /// </summary>
    /// <param name="gameCode">The game code.</param>
    /// <param name="memberId">The member.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="MatchmakingException">The server rejected the command. Match on <see cref="MatchmakingException.ErrorCode"/>.</exception>
    /// <exception cref="System.TimeoutException">No response arrived within <see cref="MatchmakingOptions.RequestTimeout"/>, or the server stopped responding.</exception>
    /// <exception cref="System.IO.IOException">The connection is closed.</exception>
    /// <exception cref="System.Net.WebSockets.WebSocketException">The network connection failed.</exception>
    /// <exception cref="System.IO.InvalidDataException">The server sent an invalid message.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>. Canceling during a send closes the connection.</exception>
    public Task KickMemberAsync(string gameCode, string memberId,
        CancellationToken cancellationToken = default) =>
        connection.CommandAsync(MatchmakingOpcode.KickTeamMatchMember, new { gameCode, memberId }, cancellationToken);

    #endregion
}
