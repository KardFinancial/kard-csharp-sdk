using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial.Organizations;

[JsonConverter(typeof(OnDemandMedium.OnDemandMediumSerializer))]
[Serializable]
public readonly record struct OnDemandMedium : IStringEnum
{
    public static readonly OnDemandMedium Push = new(Values.Push);

    public static readonly OnDemandMedium Email = new(Values.Email);

    public OnDemandMedium(string value)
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
    public static OnDemandMedium FromCustom(string value)
    {
        return new OnDemandMedium(value);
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

    public static bool operator ==(OnDemandMedium value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(OnDemandMedium value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(OnDemandMedium value) => value.Value;

    public static explicit operator OnDemandMedium(string value) => new(value);

    internal class OnDemandMediumSerializer : JsonConverter<OnDemandMedium>
    {
        public override OnDemandMedium Read(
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
            return new OnDemandMedium(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            OnDemandMedium value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override OnDemandMedium ReadAsPropertyName(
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
            return new OnDemandMedium(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            OnDemandMedium value,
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
        public const string Push = "push";

        public const string Email = "email";
    }
}
