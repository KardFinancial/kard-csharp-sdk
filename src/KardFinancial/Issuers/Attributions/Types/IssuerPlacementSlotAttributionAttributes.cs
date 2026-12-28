using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using KardFinancial;
using KardFinancial.Core;
using KardFinancial.Users;

namespace KardFinancial.Issuers;

[Serializable]
public record IssuerPlacementSlotAttributionAttributes : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("userId")]
    public required string UserId { get; set; }

    /// <summary>
    /// The slot ID (matches `state.slotId`)
    /// </summary>
    [JsonPropertyName("entityId")]
    public required string EntityId { get; set; }

    [JsonPropertyName("eventCode")]
    public required EventCode EventCode { get; set; }

    [JsonPropertyName("medium")]
    public required PlacementSlotMedium Medium { get; set; }

    /// <summary>
    /// The event time you sent
    /// </summary>
    [JsonPropertyName("eventDate")]
    public required DateTime EventDate { get; set; }

    /// <summary>
    /// When Kard recorded the event
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTime CreatedAt { get; set; }

    /// <summary>
    /// Placement context, plus `source` and `channel`. Each field is present only when you sent it.
    /// </summary>
    [JsonPropertyName("state")]
    public AttributionState? State { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
