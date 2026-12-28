using NetPlayLib.AccountService;
using NetPlayLib.AccountService.Session;

if (args is ["--verify"])
{
    await Verification.RunAsync();
    return;
}

if (args.Length != 1 || !Uri.TryCreate(args[0], UriKind.Absolute, out var url))
{
    Console.WriteLine("Usage: AccountSample <public-account-service-url> | --verify");
    return;
}

Console.Write("Username: ");
var username = Console.ReadLine() ?? "";
Console.Write("Password: ");
var password = ReadPassword();
Console.WriteLine();

var store = new MemorySessionStore();
try
{
    var user = await new Client(url, store).LoginAsync(username, password);
    var name = (await user.Profile.GetAsync()).Username;
    Console.WriteLine($"Signed in as {name}.");
    var restored = await Client.ContinueSessionAsync(store) ?? throw new InvalidOperationException("Session was lost.");
    Console.WriteLine($"Restored session for {(await restored.Profile.GetAsync()).Username}.");
    await restored.LogoutAsync();
    Console.WriteLine("Signed out.");
}
catch (ApiException error)
{
    Console.Error.WriteLine($"Account Service returned {error.ErrorCode} ({(int)error.StatusCode}).");
    Environment.ExitCode = 1;
}

static string ReadPassword()
{
    var password = new System.Text.StringBuilder();
    while (true)
    {
        var key = Console.ReadKey(intercept: true);
        if (key.Key == ConsoleKey.Enter)
            return password.ToString();
        if (key.Key == ConsoleKey.Backspace && password.Length > 0)
            password.Length--;
        else if (!char.IsControl(key.KeyChar))
            password.Append(key.KeyChar);
    }
}

internal sealed class MemorySessionStore : ISessionStore
{
    internal SessionData? Data { get; set; }
    public ValueTask<SessionData?> LoadAsync(CancellationToken cancellationToken = default) =>
        ValueTask.FromResult(Data);

    public ValueTask SaveAsync(SessionData session, CancellationToken cancellationToken = default)
    {
        Data = session;
        return ValueTask.CompletedTask;
    }

    public ValueTask DeleteAsync(CancellationToken cancellationToken = default)
    {
        Data = null;
        return ValueTask.CompletedTask;
    }
}

