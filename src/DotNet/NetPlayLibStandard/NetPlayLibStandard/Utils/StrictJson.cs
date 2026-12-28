using System.Globalization;
using System.Reflection;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

namespace NetPlayLib.Utils;

/// <summary>
/// snake_case JSON that rejects server payloads which do not match the types they are read into: a field declared
/// non-nullable must be present and not null, and values are not converted between JSON types.
/// </summary>
internal static class StrictJson
{
    #region Fields

    private static readonly UTF8Encoding Utf8 = new(false, true);

    private static readonly DefaultContractResolver Names = new StrictContractResolver
    {
        NamingStrategy = new SnakeCaseNamingStrategy()
    };

    private static readonly JsonSerializer Writer = Create(NullValueHandling.Ignore);
    private static readonly JsonSerializer Reader = Create(NullValueHandling.Include);
    private static readonly JsonSerializer LenientReader = Create(NullValueHandling.Include, numbersFromStrings: true);

    #endregion

    #region Writing

    internal static byte[] Serialize(object value)
    {
        using var buffer = new MemoryStream();
        using (var text = new StreamWriter(buffer, Utf8))
        using (var json = new JsonTextWriter(text))
            Writer.Serialize(json, value);
        return buffer.ToArray();
    }

    #endregion

    #region Reading

    /// <summary>Reads one JSON value. Strings that look like dates stay strings.</summary>
    internal static JToken Parse(ReadOnlyMemory<byte> utf8)
    {
        try
        {
            using var json = new JsonTextReader(new StringReader(Utf8.GetString(utf8.Span)))
            {
                DateParseHandling = DateParseHandling.None,
                MaxDepth = 64
            };
            var value = JToken.ReadFrom(json);
            while (json.Read())
            {
                if (json.TokenType != JsonToken.Comment)
                    throw new JsonReaderException("Unexpected data after the JSON value.");
            }

            return value;
        }
        catch (DecoderFallbackException)
        {
            throw new JsonReaderException("The JSON is not valid UTF-8.");
        }
    }

    /// <summary>The value as <typeparamref name="T"/>, or null for a JSON <c>null</c>.</summary>
    /// <param name="value">The parsed JSON.</param>
    /// <param name="numbersFromStrings">Accept a number sent as a string, as the Account Service client does.</param>
    internal static T? Deserialize<T>(JToken value, bool numbersFromStrings = false) where T : class
    {
        if (value.Type == JTokenType.Null)
            return null;

        using var json = value.CreateReader();
        return (numbersFromStrings ? LenientReader : Reader).Deserialize<T>(json);
    }

    private static JsonSerializer Create(NullValueHandling nulls, bool numbersFromStrings = false) =>
        JsonSerializer.Create(new JsonSerializerSettings
        {
            ContractResolver = Names,
            NullValueHandling = nulls,
            DateParseHandling = DateParseHandling.None,
            MetadataPropertyHandling = MetadataPropertyHandling.Ignore,
            Converters = { new ScalarConverter(numbersFromStrings) }
        });

    #endregion

    #region Nested types

    private sealed class StrictContractResolver : DefaultContractResolver
    {
        #region Contracts

        // A field declared non-nullable must be present; a nullable one may be omitted by the server.
        protected override JsonObjectContract CreateObjectContract(Type objectType)
        {
            var contract = base.CreateObjectContract(objectType);
            // Anonymous request bodies are only ever serialized; their parameters carry no nullability.
            var constructor = objectType.GetConstructors()
                .OrderByDescending(item => item.GetParameters().Length)
                .FirstOrDefault();
            if (constructor is null || contract.CreatorParameters.Count == 0)
                return contract;

            foreach (var parameter in constructor.GetParameters())
            {
                var nullable = IsNullable(parameter, constructor);
                foreach (var properties in new[] { contract.CreatorParameters, contract.Properties })
                {
                    var property = properties.FirstOrDefault(item => string.Equals(item.UnderlyingName,
                        parameter.Name, StringComparison.OrdinalIgnoreCase));
                    if (property is not null)
                        Apply(property, parameter.ParameterType, nullable);
                }
            }

            return contract;
        }

        private static void Apply(JsonProperty property, Type type, bool nullable)
        {
            if (type == typeof(JToken))
            {
                // A JSON null is kept as a value where one is required, and read as no value where it is optional.
                property.Converter = new TokenConverter(nullable);
                property.Required = nullable ? Required.Default : Required.AllowNull;
                return;
            }

            property.Required = nullable ? Required.Default : Required.Always;
        }

        #endregion

        #region Nullability

        // netstandard2.1 has no NullabilityInfoContext, so the compiler's attributes are read directly.
        private static bool IsNullable(ParameterInfo parameter, MemberInfo constructor)
        {
            if (parameter.ParameterType.IsValueType)
                return Nullable.GetUnderlyingType(parameter.ParameterType) is not null;

            var flag = Flag(parameter.CustomAttributes, "NullableAttribute")
                ?? Flag(constructor.CustomAttributes, "NullableContextAttribute");
            for (var type = constructor.DeclaringType; flag is null && type is not null; type = type.DeclaringType)
                flag = Flag(type.CustomAttributes, "NullableContextAttribute");

            // 1 is "not null"; 2 is "nullable" and 0 is unannotated.
            return flag != 1;
        }

        private static byte? Flag(IEnumerable<CustomAttributeData> attributes, string name)
        {
            var attribute = attributes.FirstOrDefault(item =>
                item.AttributeType.FullName == "System.Runtime.CompilerServices." + name);
            return attribute?.ConstructorArguments[0].Value switch
            {
                byte flag => flag,
                IReadOnlyList<CustomAttributeTypedArgument> flags => (byte?)flags[0].Value,
                _ => null
            };
        }

        #endregion
    }

    private sealed class TokenConverter : JsonConverter
    {
        #region Fields

        private readonly bool nullable;

        public override bool CanWrite => false;

        #endregion

        #region Constructors

        internal TokenConverter(bool nullable)
        {
            this.nullable = nullable;
        }

        #endregion

        #region Conversion

        public override bool CanConvert(Type objectType) => objectType == typeof(JToken);

        public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue,
            JsonSerializer serializer) =>
            reader.TokenType == JsonToken.Null
                ? nullable ? null : JValue.CreateNull()
                : JToken.ReadFrom(reader);

        public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) =>
            throw new NotSupportedException();

        #endregion
    }

    /// <summary>Newtonsoft converts <c>"1"</c> to a number and the reverse; the wire types must match.</summary>
    private sealed class ScalarConverter : JsonConverter
    {
        #region Fields

        private readonly bool numbersFromStrings;

        public override bool CanWrite => false;

        #endregion

        #region Constructors

        internal ScalarConverter(bool numbersFromStrings)
        {
            this.numbersFromStrings = numbersFromStrings;
        }

        #endregion

        #region Conversion

        public override bool CanConvert(Type objectType)
        {
            var type = Nullable.GetUnderlyingType(objectType) ?? objectType;
            return type == typeof(string) || type == typeof(bool) || type == typeof(byte)
                || type == typeof(ushort) || type == typeof(int) || type == typeof(uint)
                || type == typeof(long) || type == typeof(ulong) || type == typeof(double)
                || type == typeof(DateTimeOffset);
        }

        public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue,
            JsonSerializer serializer)
        {
            var type = Nullable.GetUnderlyingType(objectType) ?? objectType;
            var value = reader.Value;
            if (reader.TokenType == JsonToken.Null)
            {
                if (type == objectType && type.IsValueType)
                    throw Mismatch(type);
                return null;
            }

            if (type == typeof(string))
                return reader.TokenType == JsonToken.String ? value : throw Mismatch(type);
            if (type == typeof(bool))
                return reader.TokenType == JsonToken.Boolean ? value : throw Mismatch(type);
            if (type == typeof(DateTimeOffset))
            {
                return reader.TokenType == JsonToken.String && DateTimeOffset.TryParse((string)value!,
                    CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var time)
                    ? time
                    : throw Mismatch(type);
            }

            var numericString = numbersFromStrings && reader.TokenType == JsonToken.String;
            if (!numericString && reader.TokenType != JsonToken.Integer
                && (type != typeof(double) || reader.TokenType != JsonToken.Float))
                throw Mismatch(type);

            try
            {
                return Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
            }
            catch (Exception error) when (error is OverflowException or InvalidCastException or FormatException)
            {
                throw Mismatch(type);
            }
        }

        public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) =>
            throw new NotSupportedException();

        private static JsonSerializationException Mismatch(Type type) =>
            new($"A JSON value is not a valid {type.Name}.");

        #endregion
    }

    #endregion
}
