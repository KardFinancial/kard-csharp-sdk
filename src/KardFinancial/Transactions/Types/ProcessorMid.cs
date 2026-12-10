// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using global::System.Text.Json;
using global::System.Text.Json.Nodes;
using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial;

[JsonConverter(typeof(ProcessorMid.JsonConverter))]
[Serializable]
public record ProcessorMid
{
    internal ProcessorMid(string type, object? value)
    {
        Processor = type;
        Value = value;
    }

    /// <summary>
    /// Create an instance of ProcessorMid with <see cref="ProcessorMid.Visa"/>.
    /// </summary>
    public ProcessorMid(ProcessorMid.Visa value)
    {
        Processor = "VISA";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of ProcessorMid with <see cref="ProcessorMid.Mastercard"/>.
    /// </summary>
    public ProcessorMid(ProcessorMid.Mastercard value)
    {
        Processor = "MASTERCARD";
        Value = value.Value;
    }

    /// <summary>
    /// Discriminant value
    /// </summary>
    [JsonPropertyName("processor")]
    public string Processor { get; internal set; }

    /// <summary>
    /// Discriminated union value
    /// </summary>
    public object? Value { get; internal set; }

    /// <summary>
    /// Returns true if <see cref="Processor"/> is "VISA"
    /// </summary>
    public bool IsVisa => Processor == "VISA";

    /// <summary>
    /// Returns true if <see cref="Processor"/> is "MASTERCARD"
    /// </summary>
    public bool IsMastercard => Processor == "MASTERCARD";

    /// <summary>
    /// Returns the value as a <see cref="KardFinancial.VisaMid"/> if <see cref="Processor"/> is 'VISA', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Processor"/> is not 'VISA'.</exception>
    public KardFinancial.VisaMid AsVisa() =>
        IsVisa
            ? (KardFinancial.VisaMid)Value!
            : throw new global::System.Exception("ProcessorMid.Processor is not 'VISA'");

    /// <summary>
    /// Returns the value as a <see cref="KardFinancial.MastercardMid"/> if <see cref="Processor"/> is 'MASTERCARD', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Processor"/> is not 'MASTERCARD'.</exception>
    public KardFinancial.MastercardMid AsMastercard() =>
        IsMastercard
            ? (KardFinancial.MastercardMid)Value!
            : throw new global::System.Exception("ProcessorMid.Processor is not 'MASTERCARD'");

    public T Match<T>(
        Func<KardFinancial.VisaMid, T> onVisa,
        Func<KardFinancial.MastercardMid, T> onMastercard,
        Func<string, object?, T> onUnknown_
    )
    {
        return Processor switch
        {
            "VISA" => onVisa(AsVisa()),
            "MASTERCARD" => onMastercard(AsMastercard()),
            _ => onUnknown_(Processor, Value),
        };
    }

    public void Visit(
        Action<KardFinancial.VisaMid> onVisa,
        Action<KardFinancial.MastercardMid> onMastercard,
        Action<string, object?> onUnknown_
    )
    {
        switch (Processor)
        {
            case "VISA":
                onVisa(AsVisa());
                break;
            case "MASTERCARD":
                onMastercard(AsMastercard());
                break;
            default:
                onUnknown_(Processor, Value);
                break;
        }
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="KardFinancial.VisaMid"/> and returns true if successful.
    /// </summary>
    public bool TryAsVisa(out KardFinancial.VisaMid? value)
    {
        if (Processor == "VISA")
        {
            value = (KardFinancial.VisaMid)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="KardFinancial.MastercardMid"/> and returns true if successful.
    /// </summary>
    public bool TryAsMastercard(out KardFinancial.MastercardMid? value)
    {
        if (Processor == "MASTERCARD")
        {
            value = (KardFinancial.MastercardMid)Value!;
            return true;
        }
        value = null;
        return false;
    }

    public override string ToString() => JsonUtils.Serialize(this);

    public static implicit operator ProcessorMid(ProcessorMid.Visa value) => new(value);

    public static implicit operator ProcessorMid(ProcessorMid.Mastercard value) => new(value);

    [Serializable]
    internal sealed class JsonConverter : JsonConverter<ProcessorMid>
    {
        public override bool CanConvert(global::System.Type typeToConvert) =>
            typeof(ProcessorMid).IsAssignableFrom(typeToConvert);

        public override ProcessorMid Read(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var json = JsonElement.ParseValue(ref reader);
            if (!json.TryGetProperty("processor", out var discriminatorElement))
            {
                throw new JsonException("Missing discriminator property 'processor'");
            }
            if (discriminatorElement.ValueKind != JsonValueKind.String)
            {
                if (discriminatorElement.ValueKind == JsonValueKind.Null)
                {
                    throw new JsonException("Discriminator property 'processor' is null");
                }

                throw new JsonException(
                    $"Discriminator property 'processor' is not a string, instead is {discriminatorElement.ToString()}"
                );
            }

            var discriminator =
                discriminatorElement.GetString()
                ?? throw new JsonException("Discriminator property 'processor' is null");

            // Strip the discriminant property to prevent it from leaking into AdditionalProperties
            var jsonObject = System.Text.Json.Nodes.JsonObject.Create(json);
            jsonObject?.Remove("processor");
            var jsonWithoutDiscriminator =
                jsonObject != null ? JsonSerializer.SerializeToElement(jsonObject, options) : json;

            var value = discriminator switch
            {
                "VISA" => jsonWithoutDiscriminator.Deserialize<KardFinancial.VisaMid?>(options)
                    ?? throw new JsonException("Failed to deserialize KardFinancial.VisaMid"),
                "MASTERCARD" => jsonWithoutDiscriminator.Deserialize<KardFinancial.MastercardMid?>(
                    options
                ) ?? throw new JsonException("Failed to deserialize KardFinancial.MastercardMid"),
                _ => json.Deserialize<object?>(options),
            };
            return new ProcessorMid(discriminator, value);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ProcessorMid value,
            JsonSerializerOptions options
        )
        {
            JsonNode json =
                value.Processor switch
                {
                    "VISA" => JsonSerializer.SerializeToNode(value.Value, options),
                    "MASTERCARD" => JsonSerializer.SerializeToNode(value.Value, options),
                    _ => JsonSerializer.SerializeToNode(value.Value, options),
                } ?? new JsonObject();
            json["processor"] = value.Processor;
            json.WriteTo(writer, options);
        }

        public override ProcessorMid ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new JsonException("The JSON property name could not be read as a string.");
            return new ProcessorMid(stringValue, stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ProcessorMid value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Processor);
        }
    }

    /// <summary>
    /// Discriminated union type for VISA
    /// </summary>
    [Serializable]
    public struct Visa
    {
        public Visa(KardFinancial.VisaMid value)
        {
            Value = value;
        }

        internal KardFinancial.VisaMid Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ProcessorMid.Visa(KardFinancial.VisaMid value) =>
            new(value);
    }

    /// <summary>
    /// Discriminated union type for MASTERCARD
    /// </summary>
    [Serializable]
    public struct Mastercard
    {
        public Mastercard(KardFinancial.MastercardMid value)
        {
            Value = value;
        }

        internal KardFinancial.MastercardMid Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator ProcessorMid.Mastercard(
            KardFinancial.MastercardMid value
        ) => new(value);
    }
}
