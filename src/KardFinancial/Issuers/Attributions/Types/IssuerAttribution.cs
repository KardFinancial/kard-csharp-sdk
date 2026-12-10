// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using global::System.Text.Json;
using global::System.Text.Json.Nodes;
using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial.Issuers;

[JsonConverter(typeof(IssuerAttribution.JsonConverter))]
[Serializable]
public record IssuerAttribution
{
    internal IssuerAttribution(string type, object? value)
    {
        Type = type;
        Value = value;
    }

    /// <summary>
    /// Create an instance of IssuerAttribution with <see cref="IssuerAttribution.OfferAttribution"/>.
    /// </summary>
    public IssuerAttribution(IssuerAttribution.OfferAttribution value)
    {
        Type = "offerAttribution";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of IssuerAttribution with <see cref="IssuerAttribution.NotificationAttribution"/>.
    /// </summary>
    public IssuerAttribution(IssuerAttribution.NotificationAttribution value)
    {
        Type = "notificationAttribution";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of IssuerAttribution with <see cref="IssuerAttribution.PlacementSlotAttribution"/>.
    /// </summary>
    public IssuerAttribution(IssuerAttribution.PlacementSlotAttribution value)
    {
        Type = "placementSlotAttribution";
        Value = value.Value;
    }

    /// <summary>
    /// Discriminant value
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; internal set; }

    /// <summary>
    /// Discriminated union value
    /// </summary>
    public object? Value { get; internal set; }

    /// <summary>
    /// Returns true if <see cref="Type"/> is "offerAttribution"
    /// </summary>
    public bool IsOfferAttribution => Type == "offerAttribution";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "notificationAttribution"
    /// </summary>
    public bool IsNotificationAttribution => Type == "notificationAttribution";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "placementSlotAttribution"
    /// </summary>
    public bool IsPlacementSlotAttribution => Type == "placementSlotAttribution";

    /// <summary>
    /// Returns the value as a <see cref="KardFinancial.Issuers.IssuerOfferAttribution"/> if <see cref="Type"/> is 'offerAttribution', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Type"/> is not 'offerAttribution'.</exception>
    public KardFinancial.Issuers.IssuerOfferAttribution AsOfferAttribution() =>
        IsOfferAttribution
            ? (KardFinancial.Issuers.IssuerOfferAttribution)Value!
            : throw new global::System.Exception(
                "IssuerAttribution.Type is not 'offerAttribution'"
            );

    /// <summary>
    /// Returns the value as a <see cref="KardFinancial.Issuers.IssuerNotificationAttribution"/> if <see cref="Type"/> is 'notificationAttribution', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Type"/> is not 'notificationAttribution'.</exception>
    public KardFinancial.Issuers.IssuerNotificationAttribution AsNotificationAttribution() =>
        IsNotificationAttribution
            ? (KardFinancial.Issuers.IssuerNotificationAttribution)Value!
            : throw new global::System.Exception(
                "IssuerAttribution.Type is not 'notificationAttribution'"
            );

    /// <summary>
    /// Returns the value as a <see cref="KardFinancial.Issuers.IssuerPlacementSlotAttribution"/> if <see cref="Type"/> is 'placementSlotAttribution', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Type"/> is not 'placementSlotAttribution'.</exception>
    public KardFinancial.Issuers.IssuerPlacementSlotAttribution AsPlacementSlotAttribution() =>
        IsPlacementSlotAttribution
            ? (KardFinancial.Issuers.IssuerPlacementSlotAttribution)Value!
            : throw new global::System.Exception(
                "IssuerAttribution.Type is not 'placementSlotAttribution'"
            );

    public T Match<T>(
        Func<KardFinancial.Issuers.IssuerOfferAttribution, T> onOfferAttribution,
        Func<KardFinancial.Issuers.IssuerNotificationAttribution, T> onNotificationAttribution,
        Func<KardFinancial.Issuers.IssuerPlacementSlotAttribution, T> onPlacementSlotAttribution,
        Func<string, object?, T> onUnknown_
    )
    {
        return Type switch
        {
            "offerAttribution" => onOfferAttribution(AsOfferAttribution()),
            "notificationAttribution" => onNotificationAttribution(AsNotificationAttribution()),
            "placementSlotAttribution" => onPlacementSlotAttribution(AsPlacementSlotAttribution()),
            _ => onUnknown_(Type, Value),
        };
    }

    public void Visit(
        Action<KardFinancial.Issuers.IssuerOfferAttribution> onOfferAttribution,
        Action<KardFinancial.Issuers.IssuerNotificationAttribution> onNotificationAttribution,
        Action<KardFinancial.Issuers.IssuerPlacementSlotAttribution> onPlacementSlotAttribution,
        Action<string, object?> onUnknown_
    )
    {
        switch (Type)
        {
            case "offerAttribution":
                onOfferAttribution(AsOfferAttribution());
                break;
            case "notificationAttribution":
                onNotificationAttribution(AsNotificationAttribution());
                break;
            case "placementSlotAttribution":
                onPlacementSlotAttribution(AsPlacementSlotAttribution());
                break;
            default:
                onUnknown_(Type, Value);
                break;
        }
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="KardFinancial.Issuers.IssuerOfferAttribution"/> and returns true if successful.
    /// </summary>
    public bool TryAsOfferAttribution(out KardFinancial.Issuers.IssuerOfferAttribution? value)
    {
        if (Type == "offerAttribution")
        {
            value = (KardFinancial.Issuers.IssuerOfferAttribution)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="KardFinancial.Issuers.IssuerNotificationAttribution"/> and returns true if successful.
    /// </summary>
    public bool TryAsNotificationAttribution(
        out KardFinancial.Issuers.IssuerNotificationAttribution? value
    )
    {
        if (Type == "notificationAttribution")
        {
            value = (KardFinancial.Issuers.IssuerNotificationAttribution)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="KardFinancial.Issuers.IssuerPlacementSlotAttribution"/> and returns true if successful.
    /// </summary>
    public bool TryAsPlacementSlotAttribution(
        out KardFinancial.Issuers.IssuerPlacementSlotAttribution? value
    )
    {
        if (Type == "placementSlotAttribution")
        {
            value = (KardFinancial.Issuers.IssuerPlacementSlotAttribution)Value!;
            return true;
        }
        value = null;
        return false;
    }

    public override string ToString() => JsonUtils.Serialize(this);

    public static implicit operator IssuerAttribution(IssuerAttribution.OfferAttribution value) =>
        new(value);

    public static implicit operator IssuerAttribution(
        IssuerAttribution.NotificationAttribution value
    ) => new(value);

    public static implicit operator IssuerAttribution(
        IssuerAttribution.PlacementSlotAttribution value
    ) => new(value);

    [Serializable]
    internal sealed class JsonConverter : JsonConverter<IssuerAttribution>
    {
        public override bool CanConvert(global::System.Type typeToConvert) =>
            typeof(IssuerAttribution).IsAssignableFrom(typeToConvert);

        public override IssuerAttribution Read(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var json = JsonElement.ParseValue(ref reader);
            if (!json.TryGetProperty("type", out var discriminatorElement))
            {
                throw new JsonException("Missing discriminator property 'type'");
            }
            if (discriminatorElement.ValueKind != JsonValueKind.String)
            {
                if (discriminatorElement.ValueKind == JsonValueKind.Null)
                {
                    throw new JsonException("Discriminator property 'type' is null");
                }

                throw new JsonException(
                    $"Discriminator property 'type' is not a string, instead is {discriminatorElement.ToString()}"
                );
            }

            var discriminator =
                discriminatorElement.GetString()
                ?? throw new JsonException("Discriminator property 'type' is null");

            // Strip the discriminant property to prevent it from leaking into AdditionalProperties
            var jsonObject = System.Text.Json.Nodes.JsonObject.Create(json);
            jsonObject?.Remove("type");
            var jsonWithoutDiscriminator =
                jsonObject != null ? JsonSerializer.SerializeToElement(jsonObject, options) : json;

            var value = discriminator switch
            {
                "offerAttribution" =>
                    jsonWithoutDiscriminator.Deserialize<KardFinancial.Issuers.IssuerOfferAttribution?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize KardFinancial.Issuers.IssuerOfferAttribution"
                        ),
                "notificationAttribution" =>
                    jsonWithoutDiscriminator.Deserialize<KardFinancial.Issuers.IssuerNotificationAttribution?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize KardFinancial.Issuers.IssuerNotificationAttribution"
                        ),
                "placementSlotAttribution" =>
                    jsonWithoutDiscriminator.Deserialize<KardFinancial.Issuers.IssuerPlacementSlotAttribution?>(
                        options
                    )
                        ?? throw new JsonException(
                            "Failed to deserialize KardFinancial.Issuers.IssuerPlacementSlotAttribution"
                        ),
                _ => json.Deserialize<object?>(options),
            };
            return new IssuerAttribution(discriminator, value);
        }

        public override void Write(
            Utf8JsonWriter writer,
            IssuerAttribution value,
            JsonSerializerOptions options
        )
        {
            JsonNode json =
                value.Type switch
                {
                    "offerAttribution" => JsonSerializer.SerializeToNode(value.Value, options),
                    "notificationAttribution" => JsonSerializer.SerializeToNode(
                        value.Value,
                        options
                    ),
                    "placementSlotAttribution" => JsonSerializer.SerializeToNode(
                        value.Value,
                        options
                    ),
                    _ => JsonSerializer.SerializeToNode(value.Value, options),
                } ?? new JsonObject();
            json["type"] = value.Type;
            json.WriteTo(writer, options);
        }

        public override IssuerAttribution ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new JsonException("The JSON property name could not be read as a string.");
            return new IssuerAttribution(stringValue, stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            IssuerAttribution value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Type);
        }
    }

    /// <summary>
    /// Discriminated union type for offerAttribution
    /// </summary>
    [Serializable]
    public struct OfferAttribution
    {
        public OfferAttribution(KardFinancial.Issuers.IssuerOfferAttribution value)
        {
            Value = value;
        }

        internal KardFinancial.Issuers.IssuerOfferAttribution Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator IssuerAttribution.OfferAttribution(
            KardFinancial.Issuers.IssuerOfferAttribution value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for notificationAttribution
    /// </summary>
    [Serializable]
    public struct NotificationAttribution
    {
        public NotificationAttribution(KardFinancial.Issuers.IssuerNotificationAttribution value)
        {
            Value = value;
        }

        internal KardFinancial.Issuers.IssuerNotificationAttribution Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator IssuerAttribution.NotificationAttribution(
            KardFinancial.Issuers.IssuerNotificationAttribution value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for placementSlotAttribution
    /// </summary>
    [Serializable]
    public struct PlacementSlotAttribution
    {
        public PlacementSlotAttribution(KardFinancial.Issuers.IssuerPlacementSlotAttribution value)
        {
            Value = value;
        }

        internal KardFinancial.Issuers.IssuerPlacementSlotAttribution Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator IssuerAttribution.PlacementSlotAttribution(
            KardFinancial.Issuers.IssuerPlacementSlotAttribution value
        ) => new(value);
    }
}
