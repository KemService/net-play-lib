using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace NetPlayLib.Utils;

/// <summary>Rejects server payloads that do not match the nullability of the types they are read into.</summary>
internal static class StrictJson
{
    #region Serialization options

    internal static JsonSerializerOptions Apply(JsonSerializerOptions options)
    {
        options.RespectNullableAnnotations = true;
        options.TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { RequireNonNullable } };
        return options;
    }

    // A field declared non-nullable must be present; a nullable one may be omitted by the server.
    private static void RequireNonNullable(JsonTypeInfo type)
    {
        if (type.Kind != JsonTypeInfoKind.Object)
            return;

        foreach (var property in type.Properties)
        {
            // Anonymous request bodies have no setters and are only ever serialized.
            if (property.AssociatedParameter is not null && property.Set is not null)
                property.IsRequired = !property.IsSetNullable;
        }
    }

    #endregion
}
