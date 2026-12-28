#nullable enable
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using NetPlayLib.AccountService.Session;
using Newtonsoft.Json;
using UnityEngine;

namespace NetPlayLib.UnitySupport
{
    /// <summary>
    /// Saves the session in <see cref="Application.persistentDataPath"/>, encrypted with a key derived from the
    /// device identifier. This stops a copied file from working on another device. It does not stop someone who can
    /// run code on this one; implement <see cref="ISessionStore"/> with Keychain or Keystore for that. A file that
    /// cannot be decrypted, for example after a backup is restored on another device, counts as no session.
    /// Create it on the main thread and keep one instance for each profile.
    /// </summary>
    public sealed class UnitySessionStore : ISessionStore
    {
        #region Fields

        private const int IvSize = 16;
        private const int TagSize = 32;

        private readonly object gate = new object();
        private readonly string sessionPath;
        private readonly string guestPath;
        private readonly byte[] encryptionKey;
        private readonly byte[] authenticationKey;

        /// <summary>The saved guest, to read with <see cref="SavedSession.LoadAsync"/>.</summary>
        public ISessionStore Guest => new GuestReader(this);

        /// <summary>Whether a guest is saved.</summary>
        public bool HasGuest
        {
            get
            {
                lock (gate)
                    return LoadGuest() != null;
            }
        }

        #endregion

        #region Constructors

        /// <summary>Opens the store of a profile.</summary>
        /// <param name="profile">A file name that separates saved accounts.</param>
        /// <exception cref="ArgumentException">The profile is not a valid file name.</exception>
        public UnitySessionStore(string profile = "default")
        {
            if (string.IsNullOrWhiteSpace(profile) || profile.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                throw new ArgumentException("The profile is not a valid file name.", nameof(profile));

            // Unity allows these only on the main thread; the library saves from background threads.
            var folder = Path.Combine(Application.persistentDataPath, "NetPlayLib");
            var device = SystemInfo.deviceUniqueIdentifier;

            Directory.CreateDirectory(folder);
            sessionPath = Path.Combine(folder, profile + ".session");
            guestPath = Path.Combine(folder, profile + ".guest");
            encryptionKey = DeriveKey(device, "encryption");
            authenticationKey = DeriveKey(device, "authentication");
        }

        #endregion

        #region Session

        /// <inheritdoc />
        public ValueTask<SessionData?> LoadAsync(CancellationToken cancellationToken = default)
        {
            lock (gate)
                return new ValueTask<SessionData?>(Read(sessionPath));
        }

        /// <inheritdoc />
        public ValueTask SaveAsync(SessionData session, CancellationToken cancellationToken = default)
        {
            lock (gate)
            {
                KeepGuest(Read(sessionPath));
                KeepGuest(session);
                Write(sessionPath, session);
            }

            return default;
        }

        /// <inheritdoc />
        public ValueTask DeleteAsync(CancellationToken cancellationToken = default)
        {
            lock (gate)
            {
                KeepGuest(Read(sessionPath));
                File.Delete(sessionPath);
            }

            return default;
        }

        #endregion

        #region Guest

        /// <summary>For a guest that was upgraded, linked or deleted: its token no longer works.</summary>
        public void ForgetGuest()
        {
            lock (gate)
            {
                File.Delete(guestPath);
                var session = Read(sessionPath);
                if (session?.GuestToken != null)
                    Write(sessionPath, session with { GuestToken = null });
            }
        }

        // The server returns a guest token only once, so it is also kept apart from the session: signing in to
        // another account replaces the session, and the guest must still be able to come back.
        private void KeepGuest(SessionData? session)
        {
            if (session?.GuestToken != null)
                Write(guestPath, session with
                {
                    AccessToken = null,
                    RefreshToken = null,
                    AccessTokenExpiresAt = default
                });
        }

        private SessionData? LoadGuest()
        {
            var guest = Read(guestPath);
            if (guest != null)
                return guest;

            var session = Read(sessionPath);
            return session?.GuestToken != null ? session : null;
        }

        #endregion

        #region Files

        private SessionData? Read(string path)
        {
            try
            {
                if (!File.Exists(path))
                    return null;

                var json = Decrypt(File.ReadAllBytes(path));
                return json == null ? null : JsonConvert.DeserializeObject<SessionData>(Encoding.UTF8.GetString(json));
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException
                                          || error is CryptographicException || error is JsonException)
            {
                return null;
            }
        }

        // Written beside the file and then moved over it, so that a killed app leaves the old session intact.
        private void Write(string path, SessionData session)
        {
            var temporary = path + ".tmp";
            File.WriteAllBytes(temporary, Encrypt(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(session))));
            if (File.Exists(path))
                File.Replace(temporary, path, null);
            else
                File.Move(temporary, path);
        }

        #endregion

        #region Encryption

        // The file is IV, ciphertext, then an HMAC of both.
        private byte[] Encrypt(byte[] data)
        {
            using var aes = Aes.Create();
            aes.Key = encryptionKey;
            aes.GenerateIV();
            using var encryptor = aes.CreateEncryptor();
            var body = aes.IV.Concat(encryptor.TransformFinalBlock(data, 0, data.Length)).ToArray();
            using var hmac = new HMACSHA256(authenticationKey);
            return body.Concat(hmac.ComputeHash(body)).ToArray();
        }

        // Null when the file was damaged, altered or written on another device.
        private byte[]? Decrypt(byte[] file)
        {
            var bodySize = file.Length - TagSize;
            if (bodySize <= IvSize)
                return null;

            using var hmac = new HMACSHA256(authenticationKey);
            var expected = hmac.ComputeHash(file, 0, bodySize);
            var difference = 0;
            for (var i = 0; i < TagSize; i++)
                difference |= expected[i] ^ file[bodySize + i];
            if (difference != 0)
                return null;

            using var aes = Aes.Create();
            aes.Key = encryptionKey;
            aes.IV = file.Take(IvSize).ToArray();
            using var decryptor = aes.CreateDecryptor();
            return decryptor.TransformFinalBlock(file, IvSize, bodySize - IvSize);
        }

        private static byte[] DeriveKey(string device, string purpose)
        {
            using var sha = SHA256.Create();
            return sha.ComputeHash(Encoding.UTF8.GetBytes("NetPlayLib.session\n" + purpose + "\n" + device));
        }

        #endregion

        #region Nested types

        private sealed class GuestReader : ISessionStore
        {
            #region Fields

            private readonly UnitySessionStore owner;

            #endregion

            #region Constructors

            public GuestReader(UnitySessionStore owner)
            {
                this.owner = owner;
            }

            #endregion

            #region Session

            public ValueTask<SessionData?> LoadAsync(CancellationToken cancellationToken = default)
            {
                lock (owner.gate)
                    return new ValueTask<SessionData?>(owner.LoadGuest());
            }

            public ValueTask SaveAsync(SessionData session, CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            public ValueTask DeleteAsync(CancellationToken cancellationToken = default) =>
                throw new NotSupportedException();

            #endregion
        }

        #endregion
    }
}
