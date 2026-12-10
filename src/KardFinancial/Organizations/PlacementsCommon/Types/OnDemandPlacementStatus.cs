using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial.Organizations;

[JsonConverter(typeof(OnDemandPlacementStatus.OnDemandPlacementStatusSerializer))]
[Serializable]
public readonly record struct OnDemandPlacementStatus : IStringEnum
{
    public static readonly OnDemandPlacementStatus Queued = new(Values.Queued);

    public OnDemandPlacementStatus(string value)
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
    public static OnDemandPlacementStatus FromCustom(string value)
    {
        return new OnDemandPlacementStatus(value);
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

    public static bool operator ==(OnDemandPlacementStatus value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(OnDemandPlacementStatus value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(OnDemandPlacementStatus value) => value.Value;

    public static explicit operator OnDemandPlacementStatus(string value) => new(value);

    internal class OnDemandPlacementStatusSerializer : JsonConverter<OnDemandPlacementStatus>
    {
        public override OnDemandPlacementStatus Read(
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
            return new OnDemandPlacementStatus(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            OnDemandPlacementStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override OnDemandPlacementStatus ReadAsPropertyName(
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
            return new OnDemandPlacementStatus(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            OnDemandPlacementStatus value,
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
        public const string Queued = "queued";
    }
}
