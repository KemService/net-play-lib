using System.Net;
using System.Text.Json;

namespace NetPlayLib.AccountService.Session;

internal sealed class AccountSession
{
    #region Fields

    private readonly AccountClient client;
    private readonly ISessionStore? store;
    private readonly SemaphoreSlim changes = new(1, 1);
    private SessionData data;
    private int status = (int)AccountSessionStatus.SignedIn;

    internal Uri AccountServiceUrl => client.AccountServiceUrl;
    internal AccountSessionStatus Status => (AccountSessionStatus)Volatile.Read(ref status);
    internal bool IsGuest => Volatile.Read(ref data).GuestToken is not null;
    internal SavedSession Saved => new(Volatile.Read(ref data));

    #endregion

    #region Constructors

    internal AccountSession(AccountClient client, ISessionStore? store, SessionData initialData)
    {
        this.client = client;
        this.store = store;
        data = initialData;
    }

    #endregion

    #region Requests

    internal Task<JsonElement> SendAsync(HttpMethod method, string path, object? body,
        CancellationToken cancellationToken) =>
        SendAsync(accessToken => client.SendAsync(method, path, body, accessToken, cancellationToken),
            cancellationToken);

    internal Task<byte[]> GetImageAsync(string path, CancellationToken cancellationToken) =>
        SendAsync(accessToken => client.GetImageAsync(path, accessToken, cancellationToken), cancellationToken);

    private async Task<T> SendAsync<T>(Func<string?, Task<T>> send, CancellationToken cancellationToken)
    {
        var snapshot = await EnsureAccessTokenAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            return await send(snapshot.AccessToken).ConfigureAwait(false);
        }
        catch (AccountException error) when (error.IsInvalidToken)
        {
            snapshot = await EnsureAccessTokenAsync(snapshot.AccessToken, cancellationToken).ConfigureAwait(false);
            try
            {
                return await send(snapshot.AccessToken).ConfigureAwait(false);
            }
            catch (AccountException retryError) when (retryError.IsInvalidToken)
            {
                await InvalidateIfCurrentAsync(snapshot, CancellationToken.None).ConfigureAwait(false);
                throw;
            }
        }
    }

    private async Task<JsonElement> SendLockedAsync(HttpMethod method, string path, object? body,
        CancellationToken cancellationToken)
    {
        var snapshot = await EnsureAccessTokenLockedAsync(null, cancellationToken).ConfigureAwait(false);
        try
        {
            return await SendOnceAsync(snapshot).ConfigureAwait(false);
        }
        catch (AccountException error) when (error.IsInvalidToken)
        {
            snapshot = await EnsureAccessTokenLockedAsync(snapshot.AccessToken, cancellationToken).ConfigureAwait(false);
            try
            {
                return await SendOnceAsync(snapshot).ConfigureAwait(false);
            }
            catch (AccountException retryError) when (retryError.IsInvalidToken)
            {
                await ClearAsync(AccountSessionStatus.AuthenticationRequired).ConfigureAwait(false);
                throw;
            }
        }

        Task<JsonElement> SendOnceAsync(SessionData credentials)
        {
            cancellationToken.ThrowIfCancellationRequested();
            // Once submitted, finish session-changing requests so local credentials follow the server result.
            var requestCancellation = method == HttpMethod.Get ? cancellationToken : CancellationToken.None;
            return client.SendAsync(method, path, body, credentials.AccessToken, requestCancellation);
        }
    }

    #endregion

    #region Access token

    internal Task<SessionData> EnsureAccessTokenAsync(CancellationToken cancellationToken) =>
        EnsureAccessTokenAsync(null, cancellationToken);

    internal async Task<SessionData> EnsureAccessTokenAsync(string? rejectedToken, CancellationToken cancellationToken)
    {
        await changes.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            return await EnsureAccessTokenLockedAsync(rejectedToken, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            changes.Release();
        }
    }

    private async Task<SessionData> EnsureAccessTokenLockedAsync(string? rejectedToken,
        CancellationToken cancellationToken)
    {
        if (Status != AccountSessionStatus.SignedIn || string.IsNullOrEmpty(data.RefreshToken))
            throw new AccountException(HttpStatusCode.Unauthorized, "INVALID_TOKEN", "Sign-in is required.", default);

        if (!string.IsNullOrEmpty(data.AccessToken) &&
            data.AccessToken != rejectedToken && data.AccessTokenExpiresAt > DateTimeOffset.UtcNow)
        {
            return data;
        }

        cancellationToken.ThrowIfCancellationRequested();
        // Once submitted, refresh can consume the old token even if its caller stops waiting.
        JsonElement response;
        try
        {
            try
            {
                response = await RefreshAsync().ConfigureAwait(false);
            }
            catch (Exception error) when (error is HttpRequestException or OperationCanceledException)
            {
                // A network failure or transport timeout is retried once.
                response = await RefreshAsync().ConfigureAwait(false);
            }
        }
        catch (AccountException error) when (error.IsInvalidToken)
        {
            await ClearAsync(AccountSessionStatus.AuthenticationRequired).ConfigureAwait(false);
            throw;
        }

        var tokens = AccountClient.Read<AccountClient.TokenResponse>(response);
        Volatile.Write(ref data, tokens.ToSessionData(AccountServiceUrl, data.GuestToken));
        await PersistAsync().ConfigureAwait(false);
        return data;

        Task<JsonElement> RefreshAsync() => client.SendAsync(HttpMethod.Post, "api/v1/auth/refresh",
            new { data.RefreshToken }, null, CancellationToken.None);
    }

    #endregion

    #region Account changes

    internal async Task LogoutAsync(CancellationToken cancellationToken)
    {
        await changes.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                if (Status == AccountSessionStatus.SignedIn)
                {
                    await SendLockedAsync(HttpMethod.Post, "api/v1/auth/logout", null, cancellationToken)
                        .ConfigureAwait(false);
                }
            }
            catch (AccountException error) when (error.IsInvalidToken)
            {
                // An invalid session already has no usable server-side credentials.
            }
            finally
            {
                // Local credentials are removed even when the server cannot be reached.
                await ClearAsync(AccountSessionStatus.SignedOut).ConfigureAwait(false);
            }
        }
        finally
        {
            changes.Release();
        }
    }

    internal async Task SetPasswordAsync(string newPassword, string? userName, bool guestOnly,
        CancellationToken cancellationToken)
    {
        await changes.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (guestOnly && !IsGuest)
                throw new InvalidOperationException("Only a guest account can be upgraded.");

            object body = userName is null ? new { newPassword } : new { newPassword, username = userName };
            await SendLockedAsync(HttpMethod.Post, "api/v1/auth/password", body, cancellationToken)
                .ConfigureAwait(false);
            await DropGuestTokenAsync().ConfigureAwait(false);
        }
        finally
        {
            changes.Release();
        }
    }

    internal async Task LinkIdentityAsync(string path, object body, CancellationToken cancellationToken)
    {
        await changes.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await SendLockedAsync(HttpMethod.Put, path, body, cancellationToken).ConfigureAwait(false);
            await DropGuestTokenAsync().ConfigureAwait(false);
        }
        finally
        {
            changes.Release();
        }
    }

    internal async Task RevokeAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        await changes.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            // The revoke response has no data. The list identifies the session making the request.
            var response = await SendLockedAsync(HttpMethod.Get, SessionClient.Path, null, cancellationToken)
                .ConfigureAwait(false);
            var isCurrent = AccountClient.Read<SessionInfo[]>(response).Any(item => item.Id == sessionId && item.Current);
            await SendLockedAsync(HttpMethod.Post, SessionClient.Path + "/revoke", new { sessionId }, cancellationToken)
                .ConfigureAwait(false);
            if (isCurrent)
                await ClearAsync(AccountSessionStatus.SignedOut).ConfigureAwait(false);
        }
        finally
        {
            changes.Release();
        }
    }

    internal async Task<AccountDeletionResult> RequestDeletionAsync(string? currentPassword, string? provider,
        string? token, string? authorizationCode, CancellationToken cancellationToken)
    {
        await changes.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var body = new Dictionary<string, string>();
            if (currentPassword is not null)
                body.Add("current_password", currentPassword);
            if (provider is not null)
                body.Add("provider", provider);
            if (token is not null)
                body.Add("token", token);
            if (authorizationCode is not null)
                body.Add("authorization_code", authorizationCode);
            if (data.GuestToken is { } guestToken)
                body.Add("guest_token", guestToken);

            var response = await SendLockedAsync(HttpMethod.Post, "api/v1/me/delete", body, cancellationToken)
                .ConfigureAwait(false);
            Volatile.Write(ref data, data with { GuestToken = null });
            await ClearAsync(AccountSessionStatus.SignedOut).ConfigureAwait(false);
            return AccountClient.Read<AccountDeletionResult>(response);
        }
        finally
        {
            changes.Release();
        }
    }

    #endregion

    #region Local state

    private async Task DropGuestTokenAsync()
    {
        if (!IsGuest)
            return;

        Volatile.Write(ref data, data with { GuestToken = null });
        await PersistAsync().ConfigureAwait(false);
    }

    private async Task InvalidateIfCurrentAsync(SessionData rejected, CancellationToken cancellationToken)
    {
        await changes.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (ReferenceEquals(data, rejected))
                await ClearAsync(AccountSessionStatus.AuthenticationRequired).ConfigureAwait(false);
        }
        finally
        {
            changes.Release();
        }
    }

    private async Task ClearAsync(AccountSessionStatus newStatus)
    {
        Volatile.Write(ref status, (int)newStatus);
        Volatile.Write(ref data, data with
        {
            AccessToken = null,
            RefreshToken = null,
            AccessTokenExpiresAt = default
        });

        if (store is not null && data.GuestToken is null)
            await store.DeleteAsync(CancellationToken.None).ConfigureAwait(false);
        else
            await PersistAsync().ConfigureAwait(false);
    }

    private async Task PersistAsync()
    {
        if (store is not null)
            await store.SaveAsync(data, CancellationToken.None).ConfigureAwait(false);
    }

    #endregion
}
