using System.Text.Json;
using System.Text.Json.Serialization;
using NetPlayLib.GameRelay.Room;
using NetPlayLib.Utils;

namespace NetPlayLib.GameRelay.Protocol;

internal static class RelayJson
{
    #region Fields

    internal static readonly JsonSerializerOptions Options = StrictJson.Apply(new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    });

    #endregion

    #region Decoding

    internal static T Read<T>(JsonElement data)
    {
        T? value;
        try
        {
            value = data.Deserialize<T>(Options);
        }
        catch (JsonException)
        {
            // The original message can quote payload content.
            throw Invalid<T>();
        }

        // Nullability annotations do not cover list elements.
        if (value is null || value is RoomState room && room.Players.Any(player => player is null))
            throw Invalid<T>();
        return value;
    }

    private static InvalidDataException Invalid<T>() => new($"Invalid relay payload for {typeof(T).Name}.");

    #endregion
}
