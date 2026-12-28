using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial.Issuers;

[JsonConverter(typeof(AttributionMedium.AttributionMediumSerializer))]
[Serializable]
public readonly record struct AttributionMedium : IStringEnum
{
    public static readonly AttributionMedium Browse = new(Values.Browse);

    public static readonly AttributionMedium Email = new(Values.Email);

    public static readonly AttributionMedium Map = new(Values.Map);

    public static readonly AttributionMedium Search = new(Values.Search);

    public static readonly AttributionMedium Cta = new(Values.Cta);

    public static readonly AttributionMedium Push = new(Values.Push);

    public static readonly AttributionMedium PreLogin = new(Values.PreLogin);

    public AttributionMedium(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static AttributionMedium FromCustom(string value)
    {
        return new AttributionMedium(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(AttributionMedium value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(AttributionMedium value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(AttributionMedium value) => value.Value;

    public static explicit operator AttributionMedium(string value) => new(value);

    internal class AttributionMediumSerializer : JsonConverter<AttributionMedium>
    {
        public override AttributionMedium Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON value could not be read as a string."
                );
            return new AttributionMedium(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            AttributionMedium value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override AttributionMedium ReadAsPropertyName(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON property name could not be read as a string."
                );
            return new AttributionMedium(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            AttributionMedium value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value);
        }
    }

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string Browse = "BROWSE";

        public const string Email = "EMAIL";

        public const string Map = "MAP";

        public const string Search = "SEARCH";

        public const string Cta = "CTA";

        public const string Push = "PUSH";

        public const string PreLogin = "PRE_LOGIN";
    }
}
