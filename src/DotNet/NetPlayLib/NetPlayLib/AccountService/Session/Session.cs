using System.Net;
using System.Text.Json;

namespace NetPlayLib.AccountService.Session;

internal sealed class Session(Client client, ISessionStore? store, SessionData initialData)
{
    private readonly SemaphoreSlim changes = new(1, 1);
    private SessionData data = initialData;
    private int status = (int)SessionStatus.SignedIn;

    internal Uri AccountServiceUrl => client.AccountServiceUrl;
    internal SessionStatus Status => (SessionStatus)Volatile.Read(ref status);
    internal bool IsGuest => Volatile.Read(ref data).GuestToken is not null;

    internal Task<SessionData> EnsureAccessTokenAsync(CancellationToken cancellationToken) =>
        EnsureAccessTokenAsync(null, cancellationToken);

    internal async Task<JsonElement> SendAsync(HttpMethod method, string path, object? body,
        CancellationToken cancellationToken)
    {
        var snapshot = await EnsureAccessTokenAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            return await client.SendAsync(method, path, body, snapshot.AccessToken, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (ApiException error) when (error.IsInvalidToken)
        {
            snapshot = await EnsureAccessTokenAsync(snapshot.AccessToken, cancellationToken).ConfigureAwait(false);
            try
            {
                return await client.SendAsync(method, path, body, snapshot.AccessToken, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (ApiException retryError) when (retryError.IsInvalidToken)
            {
                await InvalidateIfCurrentAsync(snapshot, CancellationToken.None).ConfigureAwait(false);
                throw;
            }
        }
    }

    internal async Task LogoutAsync(CancellationToken cancellationToken)
    {
        await changes.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (Status == SessionStatus.SignedIn)
            {
                try
                {
                    await SendSessionChangeAsync("api/v1/auth/logout", null, cancellationToken).ConfigureAwait(false);
                }
                catch (ApiException error) when (error.IsInvalidToken)
                {
                    // An invalid session already has no usable server-side credentials.
                }
            }

            await ClearAsync(SessionStatus.SignedOut).ConfigureAwait(false);
        }
        finally
        {
            changes.Release();
        }
    }

    internal async Task UpgradeGuestAsync(string newPassword, string? userName, CancellationToken cancellationToken)
    {
        await changes.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (!IsGuest)
                throw new InvalidOperationException("Only a guest account can be upgraded.");

            object body = userName is null ? new { newPassword } : new { newPassword, username = userName };
            await SendSessionChangeAsync("api/v1/auth/password", body, cancellationToken).ConfigureAwait(false);
            Volatile.Write(ref data, data with { GuestToken = null });
            await PersistAsync().ConfigureAwait(false);
        }
        finally
        {
            changes.Release();
        }
    }

    private async Task<SessionData> EnsureAccessTokenAsync(string? rejectedToken, CancellationToken cancellationToken)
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
        if (Status != SessionStatus.SignedIn || string.IsNullOrEmpty(data.RefreshToken))
            throw new ApiException(HttpStatusCode.Unauthorized, "INVALID_TOKEN", "Sign-in is required.", default);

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
            response = await client.SendAsync(HttpMethod.Post, "api/v1/auth/refresh",
                new { data.RefreshToken }, null, CancellationToken.None).ConfigureAwait(false);
        }
        catch (ApiException error) when (error.IsInvalidToken)
        {
            await ClearAsync(SessionStatus.AuthenticationRequired).ConfigureAwait(false);
            throw;
        }

        var tokens = Client.Read<Client.TokenResponse>(response);
        Volatile.Write(ref data, tokens.ToSessionData(AccountServiceUrl, data.GuestToken));
        await PersistAsync().ConfigureAwait(false);
        return data;
    }

    private async Task SendSessionChangeAsync(string path, object? body, CancellationToken cancellationToken)
    {
        var snapshot = await EnsureAccessTokenLockedAsync(null, cancellationToken).ConfigureAwait(false);
        try
        {
            await client.SendAsync(HttpMethod.Post, path, body, snapshot.AccessToken, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (ApiException error) when (error.IsInvalidToken)
        {
            snapshot = await EnsureAccessTokenLockedAsync(snapshot.AccessToken, cancellationToken).ConfigureAwait(false);
            try
            {
                await client.SendAsync(HttpMethod.Post, path, body, snapshot.AccessToken, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (ApiException retryError) when (retryError.IsInvalidToken)
            {
                await ClearAsync(SessionStatus.AuthenticationRequired).ConfigureAwait(false);
                throw;
            }
        }
    }

    private async Task InvalidateIfCurrentAsync(SessionData rejected, CancellationToken cancellationToken)
    {
        await changes.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (ReferenceEquals(data, rejected))
                await ClearAsync(SessionStatus.AuthenticationRequired).ConfigureAwait(false);
        }
        finally
        {
            changes.Release();
        }
    }

    private async Task ClearAsync(SessionStatus newStatus)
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
}
