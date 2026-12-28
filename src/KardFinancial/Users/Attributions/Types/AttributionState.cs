using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using KardFinancial;
using KardFinancial.Core;

namespace KardFinancial.Users;

[Serializable]
public record AttributionState : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The position of the offer in the list shown to the user (1-indexed)
    /// </summary>
    [JsonPropertyName("rank")]
    public int? Rank { get; set; }

    /// <summary>
    /// The active filters when the user saw the offer
    /// </summary>
    [JsonPropertyName("filters")]
    public IEnumerable<AttributionFilter>? Filters { get; set; }

    /// <summary>
    /// Unique identifier of the placement the attribution event originated from
    /// </summary>
    [JsonPropertyName("placementId")]
    public string? PlacementId { get; set; }

    /// <summary>
    /// Stable identifier for the slot within the placement
    /// </summary>
    [JsonPropertyName("slotId")]
    public string? SlotId { get; set; }

    /// <summary>
    /// Free text naming where the attribution event came from, such as a specific email
    /// or a pre-login page. Included in your attribution event files
    /// and returned in `state` when you list attributions.
    /// </summary>
    [JsonPropertyName("source")]
    public string? Source { get; set; }

    /// <summary>
    /// Free text naming where the attribution event took place, such as your website or
    /// your mobile app. Included in your attribution event files
    /// and returned in `state` when you list attributions.
    /// </summary>
    [JsonPropertyName("channel")]
    public string? Channel { get; set; }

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
