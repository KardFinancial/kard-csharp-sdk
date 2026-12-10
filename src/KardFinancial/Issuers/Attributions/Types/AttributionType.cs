using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial.Issuers;

[JsonConverter(typeof(AttributionType.AttributionTypeSerializer))]
[Serializable]
public readonly record struct AttributionType : IStringEnum
{
    public static readonly AttributionType OfferAttribution = new(Values.OfferAttribution);

    public static readonly AttributionType NotificationAttribution = new(
        Values.NotificationAttribution
    );

    public static readonly AttributionType PlacementSlotAttribution = new(
        Values.PlacementSlotAttribution
    );

    public AttributionType(string value)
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
    public static AttributionType FromCustom(string value)
    {
        return new AttributionType(value);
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

    public static bool operator ==(AttributionType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(AttributionType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(AttributionType value) => value.Value;

    public static explicit operator AttributionType(string value) => new(value);

    internal class AttributionTypeSerializer : JsonConverter<AttributionType>
    {
        public override AttributionType Read(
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
            return new AttributionType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            AttributionType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override AttributionType ReadAsPropertyName(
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
            return new AttributionType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            AttributionType value,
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
        public const string OfferAttribution = "offerAttribution";

        public const string NotificationAttribution = "notificationAttribution";

        public const string PlacementSlotAttribution = "placementSlotAttribution";
    }
}
