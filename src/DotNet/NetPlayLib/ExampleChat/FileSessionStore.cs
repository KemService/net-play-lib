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

    public async ValueTask SaveAsync(SessionData session, CancellationToken cancellationToken = default)
    {
        var bytes = ProtectedData.Protect(JsonSerializer.SerializeToUtf8Bytes(session), null,
            DataProtectionScope.CurrentUser);
        await File.WriteAllBytesAsync(path, bytes, cancellationToken).ConfigureAwait(false);
    }

    public ValueTask DeleteAsync(CancellationToken cancellationToken = default)
    {
        File.Delete(path);
        return ValueTask.CompletedTask;
    }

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
}
