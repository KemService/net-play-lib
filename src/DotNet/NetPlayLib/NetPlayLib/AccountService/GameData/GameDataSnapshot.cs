using System.Text.Json;

namespace NetPlayLib.AccountService.GameData;

/// <summary>
/// A player's data for one game at one version.
/// </summary>
/// <param name="UserData">The data, a JSON object.</param>
/// <param name="Version">Pass it back to <see cref="GameDataClient.SaveAsync"/>.</param>
public sealed record GameDataSnapshot(JsonElement UserData, long Version);

