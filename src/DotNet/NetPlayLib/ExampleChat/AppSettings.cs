using System.IO;
using System.Text.Json;

namespace ExampleChat;

/// <summary>Server addresses and the last choices. Saved between runs; it holds no secrets.</summary>
public sealed class AppSettings
{
    #region Fields

    public static readonly string Folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ExampleChat");

    private static readonly string FilePath = Path.Combine(Folder, "settings.json");

    public string AccountUrl { get; set; } = "http://localhost:8090";
    public string MatchmakingUrl { get; set; } = "ws://localhost:8080/ws/matchmaking";
    public string RelayUrl { get; set; } = "http://localhost:7778";
    public string GameCode { get; set; } = "";
    public string SoloMode { get; set; } = "";
    public string TeamMode { get; set; } = "";
    public string CustomMode { get; set; } = "";
    public string Region { get; set; } = "";
    public bool SecureRelay { get; set; }

    /// <summary><c>ws</c>, <c>tcp</c> or <c>kcp</c>, for rooms found by matchmaking.</summary>
    public string MatchTransport { get; set; } = "ws";

    #endregion

    #region Storage

    public static AppSettings Load()
    {
        try
        {
            return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new AppSettings();
        }
        catch (Exception error) when (error is IOException or JsonException or UnauthorizedAccessException)
        {
            return new AppSettings();
        }
    }

    public void Save()
    {
        Directory.CreateDirectory(Folder);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(this));
    }

    #endregion
}
