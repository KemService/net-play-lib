using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using NetPlayLib.AccountService;
using NetPlayLib.AccountService.GameData;
using NetPlayLib.AccountService.Profile;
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
        await CheckRemainingApisAsync();
        await CheckGuestDeletionAsync();
        await CheckBlockingApisAsync();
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

    private static async Task CheckRemainingApisAsync()
    {
        var store = new MemorySessionStore();
        var currentId = Guid.Parse("5a1f0c3e-2b7d-4c9a-8e14-6d0b9f3a2c71");
        var otherId = Guid.Parse("9c6e2d81-4f0a-4b35-a7c9-1e8d5b0f4a26");
        var now = DateTimeOffset.UtcNow;
        var sessionList = new[]
        {
            new { id = currentId, ip = "192.0.2.1", user_agent = "AccountSample", created_at = now,
                last_used_at = now, expires_at = now.AddDays(1), current = true },
            new { id = otherId, ip = "192.0.2.2", user_agent = "AccountSample", created_at = now,
                last_used_at = now, expires_at = now.AddDays(1), current = false }
        };
        var steps = new Queue<(HttpMethod Method, string Path, string? Bearer, string? Body, HttpResponseMessage Response)>();
        using var transport = new HttpClient(new Stub(async request =>
        {
            var step = steps.Dequeue();
            Check(request.Method == step.Method && request.RequestUri!.AbsolutePath == "/account/" + step.Path,
                $"Expected {step.Method} {step.Path}.");
            Check(step.Bearer is null ? request.Headers.Authorization is null :
                request.Headers.Authorization?.Scheme == "Bearer" &&
                request.Headers.Authorization.Parameter == step.Bearer, $"Incorrect authentication for {step.Path}.");
            var body = await ReadBodyAsync(request);
            if (step.Body is null)
                Check(body.ValueKind == JsonValueKind.Undefined, $"Unexpected body for {step.Path}.");
            else
            {
                using var expected = JsonDocument.Parse(step.Body);
                Check(JsonElement.DeepEquals(expected.RootElement, body), $"Incorrect body for {step.Path}.");
            }

            return step.Response;
        }));

        var client = new Client(Provider, store, transport);
        const string auth = "api/v1/auth/";
        const string me = "api/v1/me";
        void Expect(HttpMethod method, string path, string? bearer, string? body, HttpResponseMessage response) =>
            steps.Enqueue((method, path, bearer, body, response));

        Expect(HttpMethod.Get, "healthz", null, null, Ok(new { status = "ok" }));
        Check(await client.CheckHealthAsync() == "ok", "Health returns the status.");
        Expect(HttpMethod.Get, "healthz", null, null, Error(HttpStatusCode.ServiceUnavailable, "SERVICE_UNAVAILABLE"));
        await CheckApiErrorAsync(() => client.CheckHealthAsync(), "SERVICE_UNAVAILABLE");
        Expect(HttpMethod.Post, auth + "password/forgot", null, """{"email":"user@example.test"}""", Ok(null));
        await client.RequestPasswordResetAsync("user@example.test");
        Expect(HttpMethod.Post, auth + "password/reset", null,
            """{"email":"user@example.test","code":"012345","new_password":"new-password"}""", Ok(null));
        await client.ResetPasswordAsync("user@example.test", "012345", "new-password");
        Check(store.Data is null, "Password recovery does not sign in.");

        Expect(HttpMethod.Post, auth + "social", null,
            """{"provider":"apple","token":"apple-test-token","display_name":"Player"}""",
            Ok(new { access_token = "social-access", refresh_token = "social-refresh", expires_in = 3600, created = true },
                HttpStatusCode.Created));
        var (user, created) = await client.LoginSocialAsync("apple", "apple-test-token", "Player");
        const string social = "social-access";
        Check(created && store.Data?.AccessToken == social, "Social sign-in reports creation and saves the session.");

        Expect(HttpMethod.Patch, me, social, """{"email":"","current_password":"old-password"}""",
            Ok(new { id = "player-1", email = "" }));
        var profile = await user.Profile.UpdateAsync(new ProfileUpdate(Email: ""), "old-password");
        Check(profile.Email == "", "Profile update deserializes the updated profile.");
        Expect(HttpMethod.Post, me + "/email/verification", social, "{}", Ok(null));
        await user.Profile.RequestEmailVerificationAsync();
        Expect(HttpMethod.Post, me + "/email/verify", social, """{"code":"012345"}""", Ok(null));
        await user.Profile.VerifyEmailAsync("012345");

        Expect(HttpMethod.Get, auth + "identities", social, null,
            Ok(new { has_password = false, providers = new[] { "apple" }, is_guest = false }));
        var identity = await user.Identities.GetAsync();
        Check(!identity.HasPassword && identity.Providers.SequenceEqual(new[] { "apple" }),
            "Identity list returns the sign-in methods.");
        Expect(HttpMethod.Put, auth + "identities", social, """{"provider":"google","token":"expired"}""",
            Error(HttpStatusCode.Unauthorized, "SOCIAL_TOKEN_INVALID"));
        await CheckApiErrorAsync(() => user.Identities.LinkAsync("google", "expired"), "SOCIAL_TOKEN_INVALID");
        Check(store.Data?.AccessToken == social, "A rejected provider token does not refresh the account session.");
        Expect(HttpMethod.Put, auth + "identities", social, """{"provider":"google","token":"google-test-token"}""",
            Ok(null));
        await user.Identities.LinkAsync("google", "google-test-token");

        Expect(HttpMethod.Post, auth + "password", social, """{"new_password":"first-password"}""", Ok(null));
        await user.Password.SetAsync("first-password");
        Expect(HttpMethod.Post, auth + "password", social,
            """{"current_password":"first-password","new_password":"new-password"}""", Ok(null));
        await user.Password.ChangeAsync("first-password", "new-password");
        Expect(HttpMethod.Delete, auth + "identities", social,
            """{"provider":"google","current_password":"new-password"}""", Ok(null));
        await user.Identities.UnlinkAsync("google", "new-password");

        Expect(HttpMethod.Get, auth + "sessions", social, null, Ok(sessionList));
        var sessions = await user.Sessions.ListAsync();
        Check(sessions.Count == 2 && sessions[0].Id == currentId && sessions[0].Current &&
            sessions[0].ExpiresAt == now.AddDays(1), "Session list includes the current device and its expiry.");
        Expect(HttpMethod.Get, auth + "sessions", social, null, Ok(sessionList));
        Expect(HttpMethod.Post, auth + "sessions/revoke", social, $$"""{"session_id":"{{otherId}}"}""", Ok(null));
        await user.Sessions.RevokeAsync(otherId);
        Check(store.Data?.AccessToken == social, "Revoking another device preserves this session.");
        Expect(HttpMethod.Delete, auth + "sessions", social, null, Ok(null));
        await user.Sessions.RevokeOthersAsync();
        Expect(HttpMethod.Get, auth + "sessions", social, null, Ok(sessionList));
        Expect(HttpMethod.Post, auth + "sessions/revoke", social, $$"""{"session_id":"{{currentId}}"}""", Ok(null));
        await user.Sessions.RevokeAsync(currentId);
        Check(store.Data is null && user.SessionStatus == SessionStatus.SignedOut,
            "Revoking the current device clears the saved session.");

        Expect(HttpMethod.Post, auth + "guest", null, "{}", Ok(Pair("guest", "guest-credential")));
        var guest = await client.LoginGuestAsync();
        Expect(HttpMethod.Put, auth + "identities", "guest-access",
            """{"provider":"apple","token":"apple-test-token"}""", Ok(null));
        await guest.Identities.LinkAsync("apple", "apple-test-token");
        Check(!guest.IsGuest && store.Data is { GuestToken: null, AccessToken: "guest-access" },
            "Linking a guest keeps the session and removes the guest credential.");
        Expect(HttpMethod.Post, me + "/delete", "guest-access",
            """{"current_password":"wrong-password"}""", Error(HttpStatusCode.BadRequest, "VALIDATION_ERROR"));
        await CheckApiErrorAsync(() => guest.RequestDeletionAsync(currentPassword: "wrong-password"), "VALIDATION_ERROR");
        Check(store.Data?.AccessToken == "guest-access", "Unsuccessful deletion preserves the session.");
        Expect(HttpMethod.Post, me + "/delete", "guest-access",
            """{"provider":"apple","token":"apple-test-token","authorization_code":"test-code"}""",
            Ok(new { archived_at = now, deletable_at = now.AddDays(30), apple_revoked = true }));
        var result = await guest.RequestDeletionAsync(provider: "apple", token: "apple-test-token",
            authorizationCode: "test-code");
        Check(result.AppleRevoked && result.DeletableAt == now.AddDays(30) && store.Data is null &&
            guest.SessionStatus == SessionStatus.SignedOut, "Deletion returns its receipt and clears the saved session.");
        Check(steps.Count == 0, "Every expected Account Service request was sent.");
    }

    private static async Task CheckGuestDeletionAsync()
    {
        var store = new MemorySessionStore();
        var now = DateTimeOffset.UtcNow;
        using var transport = new HttpClient(new Stub(async request =>
        {
            if (request.RequestUri!.AbsolutePath == "/account/api/v1/auth/guest")
                return Ok(Pair("guest", "guest-credential"));

            var body = await ReadBodyAsync(request);
            Check(request.RequestUri.AbsolutePath == "/account/api/v1/me/delete" &&
                body.GetProperty("guest_token").GetString() == "guest-credential",
                "Guest deletion supplies the stored credential.");
            return Ok(new { archived_at = now, deletable_at = now.AddDays(30), apple_revoked = false });
        }));
        var user = await new Client(Provider, store, transport).LoginGuestAsync();
        await user.RequestDeletionAsync();
        Check(!user.IsGuest && store.Data is null && user.SessionStatus == SessionStatus.SignedOut,
            "Guest deletion clears both session and guest credentials.");
    }

    private static async Task CheckBlockingApisAsync()
    {
        Type[] clients =
        [
            typeof(Client), typeof(NetPlayLib.User), typeof(ProfileClient), typeof(GameDataClient),
            typeof(NetPlayLib.AccountService.Identity.IdentityClient),
            typeof(NetPlayLib.AccountService.Password.PasswordClient), typeof(SessionClient)
        ];
        var count = 0;
        foreach (var clientType in clients)
        {
            foreach (var asyncMethod in clientType.GetMethods().Where(method => method.Name.EndsWith("Async", StringComparison.Ordinal)))
            {
                var parameters = asyncMethod.GetParameters()
                    .Where(parameter => parameter.ParameterType != typeof(CancellationToken)).ToArray();
                var blockingMethod = clientType.GetMethod(asyncMethod.Name[..^5],
                    parameters.Select(parameter => parameter.ParameterType).ToArray());
                var returnType = asyncMethod.ReturnType == typeof(Task)
                    ? typeof(void)
                    : asyncMethod.ReturnType.GetGenericArguments().Single();
                Check(blockingMethod is not null && blockingMethod.ReturnType == returnType &&
                    blockingMethod.IsStatic == asyncMethod.IsStatic,
                    $"Missing or incompatible blocking counterpart for {clientType.Name}.{asyncMethod.Name}.");
                count++;
            }
        }

        Check(count == 25, "All 25 Account SDK methods have blocking counterparts.");

        var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            // This context has no message pump while the caller is blocked.
            SynchronizationContext.SetSynchronizationContext(new BlockingCallerContext());
            try
            {
                using var transport = new HttpClient(new Stub(async request =>
                {
                    await Task.Yield();
                    return request.RequestUri!.AbsolutePath.EndsWith("/auth/login", StringComparison.Ordinal)
                        ? Ok(Pair("blocking"))
                        : Error(HttpStatusCode.ServiceUnavailable, "SERVICE_UNAVAILABLE");
                }));
                var store = new YieldingSessionStore();
                var client = new Client(Provider, store, transport);
                var user = client.Login("player", "test-password");
                var restored = Client.ContinueSession(store, transport);
                Check(restored is not null && restored.AccountServiceUrl == user.AccountServiceUrl,
                    "Blocking login saves a session and blocking restoration loads it.");
                try
                {
                    client.CheckHealth();
                    throw new InvalidOperationException("Expected a blocking API error.");
                }
                catch (ApiException error) when (error.ErrorCode == "SERVICE_UNAVAILABLE")
                {
                }

                completed.SetResult();
            }
            catch (Exception error)
            {
                completed.SetException(error);
            }
            finally
            {
                SynchronizationContext.SetSynchronizationContext(null);
            }
        }) { IsBackground = true };

        thread.Start();
        await completed.Task.WaitAsync(TimeSpan.FromSeconds(5));
    }

    private sealed class BlockingCallerContext : SynchronizationContext
    {
        public override void Post(SendOrPostCallback callback, object? state)
        {
            // A continuation posted here cannot run until the blocking call returns.
        }
    }

    private sealed class YieldingSessionStore : ISessionStore
    {
        private SessionData? data;

        public async ValueTask<SessionData?> LoadAsync(CancellationToken cancellationToken = default)
        {
            await Task.Yield();
            return data;
        }

        public async ValueTask SaveAsync(SessionData session, CancellationToken cancellationToken = default)
        {
            await Task.Yield();
            data = session;
        }

        public ValueTask DeleteAsync(CancellationToken cancellationToken = default)
        {
            data = null;
            return ValueTask.CompletedTask;
        }
    }

    private static async Task CheckApiErrorAsync(Func<Task> operation, string code)
    {
        try
        {
            await operation();
            throw new InvalidOperationException($"Expected API error {code}.");
        }
        catch (ApiException error) when (error.ErrorCode == code)
        {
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
