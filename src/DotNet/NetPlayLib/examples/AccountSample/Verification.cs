using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using NetPlayLib.AccountService;
using NetPlayLib.AccountService.GameData;
using NetPlayLib.AccountService.Session;

internal static class Verification
{
    private static readonly Uri Provider = new("https://provider.example/account/");
    private static readonly Uri OtherProvider = new("https://other.example/");
    private static readonly object Profile = new { id = "player-1", username = "player", is_guest = true };

    internal static async Task RunAsync()
    {
        await CheckRefreshAndGameDataAsync();
        await CheckGuestAsync();
        await CheckMultipleProvidersAsync();
        await CheckExpiredSavedSessionAsync();
        await CheckWriteRetryAsync();
        Console.WriteLine("Account Service verification passed.");
    }

    private static async Task CheckRefreshAndGameDataAsync()
    {
        var store = new MemorySessionStore();
        var refreshCount = 0;
        var oldReads = 0;
        var bothReads = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        string? firstWrite = null;
        var writes = 0;

        using var transport = new HttpClient(new Stub(async request =>
        {
            var path = request.RequestUri!.AbsolutePath;
            var body = await ReadBodyAsync(request);
            switch (path)
            {
                case "/account/api/v1/auth/register":
                    Check(request.Headers.Authorization is null && body.GetProperty("username").GetString() == "player",
                        "Registration is unauthenticated and uses the requested username.");
                    return Ok(Pair("old"), HttpStatusCode.Created);
                case "/account/api/v1/me":
                    if (request.Headers.Authorization?.Parameter == "old-access")
                    {
                        if (Interlocked.Increment(ref oldReads) == 2)
                            bothReads.TrySetResult();
                        await bothReads.Task.WaitAsync(TimeSpan.FromSeconds(5));
                        return Error(HttpStatusCode.Unauthorized, "INVALID_TOKEN");
                    }

                    Check(request.Headers.Authorization?.Parameter == "new-access", "Retried profile uses the new token.");
                    return Ok(Profile);
                case "/account/api/v1/auth/refresh":
                    Check(body.GetProperty("refresh_token").GetString() == "old-refresh", "Refresh uses the stored pair.");
                    Check(request.Headers.Authorization is null, "Refresh is unauthenticated.");
                    Interlocked.Increment(ref refreshCount);
                    return Ok(Pair("new"));
                case "/account/api/v1/me/data/read":
                    Check(body.GetProperty("game_code").GetString() == "chess", "Game read includes the game code.");
                    return Ok(new { user_data = new { score = 10 }, version = 2 });
                case "/account/api/v1/me/data":
                    if (++writes == 1)
                    {
                        firstWrite = body.GetRawText();
                        return Ok(new { user_data = new { score = 15 }, version = 3 });
                    }

                    Check(body.GetRawText() == firstWrite, "Second writer used the original version.");
                    return Error(HttpStatusCode.Conflict, "DATA_CONFLICT", new { user_data = new { score = 15 }, version = 3 });
                case "/account/api/v1/auth/logout":
                    return Ok(null);
                default:
                    throw new InvalidOperationException($"Unexpected endpoint: {path}");
            }
        }));

        var user = await new Client(Provider, store, transport).RegisterAsync("player", "test-password");
        await Task.WhenAll(user.Profile.GetAsync(), user.Profile.GetAsync());
        Check(refreshCount == 1 && store.Data?.RefreshToken == "new-refresh", "Concurrent requests share one refresh.");
        var snapshot = await user.GameData.GetAsync("chess");
        var data = JsonSerializer.SerializeToElement(new { score = 15 });
        var saved = await user.GameData.SaveAsync("chess", data, snapshot.Version);
        Check(saved.Version == 3, "Game write returns the current version.");
        try
        {
            await user.GameData.SaveAsync("chess", data, snapshot.Version);
            throw new InvalidOperationException("A stale version must fail.");
        }
        catch (GameDataConflictException conflict)
        {
            Check(conflict.Current.Version == 3, "Conflict carries the latest snapshot.");
        }

        await user.LogoutAsync();
        Check(store.Data is null && user.SessionStatus == SessionStatus.SignedOut, "Signed-out password session is deleted.");
    }

    private static async Task CheckGuestAsync()
    {
        var store = new MemorySessionStore();
        var upgraded = false;
        using var transport = new HttpClient(new Stub(async request =>
        {
            var body = await ReadBodyAsync(request);
            switch (request.RequestUri!.AbsolutePath)
            {
                case "/account/api/v1/auth/guest":
                    if (body.TryGetProperty("guest_token", out var token))
                    {
                        Check(token.GetString() == "guest-credential", "The saved guest token is reused.");
                        return Ok(Pair("returning"));
                    }
                    return Ok(Pair("guest", "guest-credential"));
                case "/account/api/v1/auth/logout":
                    return Ok(null);
                case "/account/api/v1/auth/password":
                    Check(body.GetProperty("username").GetString() == "upgraded" &&
                        !body.TryGetProperty("current_password", out _), "Guest upgrade supplies the requested name.");
                    upgraded = true;
                    return Ok(null);
                case "/account/api/v1/me":
                    return Ok(new { id = "player-1", username = "player", is_guest = !upgraded });
                default:
                    throw new InvalidOperationException("Unexpected guest endpoint.");
            }
        }));

        var guest = await new Client(Provider, store, transport).LoginGuestAsync();
        Check(guest.IsGuest && store.Data?.GuestToken == "guest-credential", "Guest credential was saved.");
        var guestId = (await guest.Profile.GetAsync()).Id;
        await guest.LogoutAsync();
        Check(store.Data is { AccessToken: null, RefreshToken: null, GuestToken: "guest-credential" },
            "Guest logout preserves only the guest credential.");
        var restored = await Client.ContinueSessionAsync(store, httpClient: transport)
            ?? throw new InvalidOperationException("Guest restoration failed.");
        Check(restored.IsGuest && (await restored.Profile.GetAsync()).Id == guestId &&
            store.Data?.AccessToken == "returning-access", "Guest is signed in again with the same ID.");
        await restored.UpgradeGuestAsync("test-password", "upgraded");
        Check(!restored.IsGuest && store.Data is { GuestToken: null, AccessToken: "returning-access" } &&
            (await restored.Profile.GetAsync()).Id == guestId, "Upgrade preserves the user and session and drops the guest token.");
    }

    private static async Task CheckMultipleProvidersAsync()
    {
        var firstStore = new MemorySessionStore();
        var secondStore = new MemorySessionStore();
        using var transport = new HttpClient(new Stub(request =>
        {
            var host = request.RequestUri!.Host;
            if (request.RequestUri.AbsolutePath.EndsWith("/auth/login", StringComparison.Ordinal))
                return Task.FromResult(Ok(Pair(host)));
            Check(request.Headers.Authorization?.Parameter == host + "-access", "A user sends tokens only to their provider.");
            return Task.FromResult(Ok(new { id = host, username = "same-name" }));
        }));

        var first = await new Client(Provider, firstStore, transport).LoginAsync("same-name", "test-password");
        var second = await new Client(OtherProvider, secondStore, transport).LoginAsync("same-name", "test-password");
        var restored = await Client.ContinueSessionAsync(firstStore, httpClient: transport);
        Check(first.AccountServiceUrl == Provider && second.AccountServiceUrl == OtherProvider &&
            restored?.AccountServiceUrl == Provider, "Session restoration uses the URL from its store.");
        Check((await first.Profile.GetAsync()).Id != (await second.Profile.GetAsync()).Id, "Providers have independent users.");
    }

    private static async Task CheckExpiredSavedSessionAsync()
    {
        var store = new MemorySessionStore
        {
            Data = new SessionData(Provider, "old-access", "old-refresh", DateTimeOffset.UtcNow.AddMinutes(-1))
        };
        using var transport = new HttpClient(new Stub(request =>
        {
            Check(request.RequestUri!.AbsolutePath.EndsWith("/auth/refresh", StringComparison.Ordinal),
                "Known expired access token refreshes before any protected API.");
            return Task.FromResult(Error(HttpStatusCode.Unauthorized, "INVALID_TOKEN"));
        }));
        Check(await Client.ContinueSessionAsync(store, httpClient: transport) is null && store.Data is null,
            "An invalid refresh token requires sign-in and is cleared.");
    }

    private static async Task CheckWriteRetryAsync()
    {
        var writeCount = 0;
        var refreshCount = 0;
        string? originalBody = null;
        using var transport = new HttpClient(new Stub(async request =>
        {
            var path = request.RequestUri!.AbsolutePath;
            if (path.EndsWith("/auth/login", StringComparison.Ordinal))
                return Ok(Pair("original"));
            if (path.EndsWith("/auth/refresh", StringComparison.Ordinal))
            {
                refreshCount++;
                return Ok(Pair("renewed"));
            }

            Check(path.EndsWith("/me/data", StringComparison.Ordinal), "Expected the GameData write endpoint.");
            var body = (await ReadBodyAsync(request)).GetRawText();
            switch (++writeCount)
            {
                case 1:
                    originalBody = body;
                    return Error(HttpStatusCode.Unauthorized, "INVALID_TOKEN");
                case 2:
                    Check(body == originalBody && request.Headers.Authorization?.Parameter == "renewed-access",
                        "A replay keeps the original body and uses the new token.");
                    return Ok(new { user_data = new { score = 1 }, version = 1 });
                case 3:
                    throw new TaskCanceledException("Simulated transport timeout.");
                default:
                    throw new InvalidOperationException("A timed-out write must not be replayed.");
            }
        }));

        var user = await new Client(Provider, httpClient: transport).LoginAsync("player", "test-password");
        var data = JsonSerializer.SerializeToElement(new { score = 1 });
        var snapshot = await user.GameData.SaveAsync("chess", data, 0);
        Check(snapshot.Version == 1 && writeCount == 2 && refreshCount == 1, "Token rejection triggers exactly one replay.");
        try
        {
            await user.GameData.SaveAsync("chess", data, 1);
            throw new InvalidOperationException("The timeout should reach the caller.");
        }
        catch (TaskCanceledException)
        {
            Check(writeCount == 3 && refreshCount == 1, "Transport failure does not trigger refresh or retry.");
        }
    }

    private static void Check(bool passed, string description)
    {
        if (!passed)
            throw new InvalidOperationException(description);
    }

    private static async Task<JsonElement> ReadBodyAsync(HttpRequestMessage request) =>
        request.Content is null ? default : await request.Content.ReadFromJsonAsync<JsonElement>();

    private static object Pair(string prefix, string? guest = null) =>
        new { access_token = prefix + "-access", refresh_token = prefix + "-refresh", expires_in = 3600, guest_token = guest };

    private static HttpResponseMessage Ok(object? data, HttpStatusCode status = HttpStatusCode.OK) =>
        new(status) { Content = JsonContent.Create(new { success = true, data }) };

    private static HttpResponseMessage Error(HttpStatusCode status, string code, object? data = null) =>
        new(status) { Content = JsonContent.Create(new { success = false, error_code = code, data }) };

    private sealed class Stub(Func<HttpRequestMessage, Task<HttpResponseMessage>> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            respond(request);
    }
}
