using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NetPlayLib.GameRelay.Room;
using NetPlayLib.Utils;

namespace NetPlayLib.GameRelay.Protocol;

internal static class RelayJson
{
    #region Decoding

    internal static T Read<T>(JToken data) where T : class
    {
        T? value;
        try
        {
            value = StrictJson.Deserialize<T>(data);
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
