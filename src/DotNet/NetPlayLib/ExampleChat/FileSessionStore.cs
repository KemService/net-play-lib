using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using NetPlayLib.AccountService.Session;

namespace ExampleChat;

/// <summary>
/// One saved session per profile, encrypted for the Windows user. A profile is held by one window at a time,
/// because two windows rotating the same refresh token would sign each other out.
/// </summary>
internal sealed class FileSessionStore : ISessionStore, IDisposable
{
    #region Fields

    private readonly FileStream profileLock;
    private readonly string path;

    public string Profile { get; }

    #endregion

    #region Constructors

    private FileSessionStore(string profile, FileStream profileLock)
    {
        Profile = profile;
        this.profileLock = profileLock;
        path = Path.ChangeExtension(profileLock.Name, ".session");
    }

    #endregion

    #region Profiles

    /// <summary>Takes the profile, or returns <c>null</c> when another window holds it.</summary>
    public static FileSessionStore? TryOpen(string profile)
    {
        if (string.IsNullOrWhiteSpace(profile) || profile.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            throw new ArgumentException("Tên profile không hợp lệ.");

        Directory.CreateDirectory(AppSettings.Folder);
        try
        {
            var stream = new FileStream(Path.Combine(AppSettings.Folder, profile + ".lock"),
                FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            return new FileSessionStore(profile, stream);
        }
        catch (IOException)
        {
            return null;
        }
    }

    #endregion

    #region Session

    public async ValueTask<SessionData?> LoadAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(path))
            return null;
        var bytes = await File.ReadAllBytesAsync(path, cancellationToken).ConfigureAwait(false);
        return JsonSerializer.Deserialize<SessionData>(
            ProtectedData.Unprotect(bytes, null, DataProtectionScope.CurrentUser));
    }

    public ValueTask SaveAsync(SessionData session, CancellationToken cancellationToken = default)
    {
        KeepGuest(Read(path));
        KeepGuest(session);
        Write(path, session);
        return ValueTask.CompletedTask;
    }

    public ValueTask DeleteAsync(CancellationToken cancellationToken = default)
    {
        KeepGuest(Read(path));
        File.Delete(path);
        return ValueTask.CompletedTask;
    }

    #endregion

    #region Guest

    // The server returns a guest token only once, so it is also kept apart from the session: signing in to
    // another account replaces the session, and the guest must still be able to come back.
    private string GuestPath => Path.ChangeExtension(path, ".guest");

    /// <summary>The saved guest of this profile, to read with <see cref="SavedSession.LoadAsync"/>.</summary>
    public ISessionStore Guest => new GuestReader(this);

    public bool HasGuest => LoadGuest() is not null;

    /// <summary>For a guest that was upgraded, linked or deleted: its token no longer works.</summary>
    public void ForgetGuest()
    {
        File.Delete(GuestPath);
        if (Read(path) is { GuestToken: not null } session)
            Write(path, session with { GuestToken = null });
    }

    /// <summary>The profiles that hold a saved guest.</summary>
    public static IEnumerable<string> ProfilesWithGuest() =>
        Directory.EnumerateFiles(AppSettings.Folder, "*.guest")
            .Concat(Directory.EnumerateFiles(AppSettings.Folder, "*.session"))
            .Where(file => Read(file)?.GuestToken is not null)
            .Select(file => Path.GetFileNameWithoutExtension(file))
            .Distinct()
            .Order();

    // A session saved before the guest had its own file still holds the token.
    private SessionData? LoadGuest() =>
        Read(GuestPath) ?? (Read(path) is { GuestToken: not null } session ? session : null);

    private void KeepGuest(SessionData? session)
    {
        if (session?.GuestToken is not null)
            Write(GuestPath, session with
            {
                AccessToken = null,
                RefreshToken = null,
                AccessTokenExpiresAt = default
            });
    }

    #endregion

    #region Files

    private static SessionData? Read(string file)
    {
        try
        {
            return File.Exists(file)
                ? JsonSerializer.Deserialize<SessionData>(
                    ProtectedData.Unprotect(File.ReadAllBytes(file), null, DataProtectionScope.CurrentUser))
                : null;
        }
        catch (Exception error) when (error is IOException or JsonException or CryptographicException
                                          or UnauthorizedAccessException)
        {
            return null;
        }
    }

    private static void Write(string file, SessionData session) =>
        File.WriteAllBytes(file, ProtectedData.Protect(JsonSerializer.SerializeToUtf8Bytes(session), null,
            DataProtectionScope.CurrentUser));

    #endregion

    #region Match seat

    // Kept apart from the session, encrypted the same way: the token alone takes back the seat.
    private string SeatPath => Path.ChangeExtension(path, ".seat");

    public RejoinSeat? LoadSeat()
    {
        try
        {
            return File.Exists(SeatPath)
                ? JsonSerializer.Deserialize<RejoinSeat>(ProtectedData.Unprotect(File.ReadAllBytes(SeatPath), null,
                    DataProtectionScope.CurrentUser))
                : null;
        }
        catch (Exception error) when (error is IOException or JsonException or CryptographicException
                                          or UnauthorizedAccessException)
        {
            return null;
        }
    }

    public void SaveSeat(RejoinSeat? seat)
    {
        if (seat is null)
            File.Delete(SeatPath);
        else
            File.WriteAllBytes(SeatPath, ProtectedData.Protect(JsonSerializer.SerializeToUtf8Bytes(seat), null,
                DataProtectionScope.CurrentUser));
    }

    #endregion

    #region Disposal

    public void Dispose() => profileLock.Dispose();

    #endregion

    #region Nested types

    private sealed class GuestReader : ISessionStore
    {
        #region Fields

        private readonly FileSessionStore owner;

        #endregion

        #region Constructors

        public GuestReader(FileSessionStore owner) => this.owner = owner;

        #endregion

        #region Session

        public ValueTask<SessionData?> LoadAsync(CancellationToken cancellationToken = default) =>
            ValueTask.FromResult(owner.LoadGuest());

        public ValueTask SaveAsync(SessionData session, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public ValueTask DeleteAsync(CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        #endregion
    }

    #endregion
}
