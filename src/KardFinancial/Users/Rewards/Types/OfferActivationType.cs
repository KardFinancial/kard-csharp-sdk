using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial.Users;

[JsonConverter(typeof(OfferActivationType.OfferActivationTypeSerializer))]
[Serializable]
public readonly record struct OfferActivationType : IStringEnum
{
    /// <summary>
    /// The user activates the offer, for example by tapping it.
    /// </summary>
    public static readonly OfferActivationType Activate = new(Values.Activate);

    /// <summary>
    /// The user is shown the offer.
    /// </summary>
    public static readonly OfferActivationType Impression = new(Values.Impression);

    /// <summary>
    /// Reserved for future use; not returned today.
    /// </summary>
    public static readonly OfferActivationType Custom = new(Values.Custom);

    public OfferActivationType(string value)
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
    public static OfferActivationType FromCustom(string value)
    {
        return new OfferActivationType(value);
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

    public static bool operator ==(OfferActivationType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(OfferActivationType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(OfferActivationType value) => value.Value;

    public static explicit operator OfferActivationType(string value) => new(value);

    internal class OfferActivationTypeSerializer : JsonConverter<OfferActivationType>
    {
        public override OfferActivationType Read(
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
            return new OfferActivationType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            OfferActivationType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override OfferActivationType ReadAsPropertyName(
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
            return new OfferActivationType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            OfferActivationType value,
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
        /// <summary>
        /// The user activates the offer, for example by tapping it.
        /// </summary>
        public const string Activate = "ACTIVATE";

        /// <summary>
        /// The user is shown the offer.
        /// </summary>
        public const string Impression = "IMPRESSION";

        /// <summary>
        /// Reserved for future use; not returned today.
        /// </summary>
        public const string Custom = "CUSTOM";
    }
}
