using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using KardFinancial;
using KardFinancial.Core;

namespace KardFinancial.Organizations;

/// <summary>
/// Attributes for an on-demand placement fire
/// </summary>
[Serializable]
public record CreateOnDemandPlacementAttributes : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Delivery medium for the fire (`push` or `email`)
    /// </summary>
    [JsonPropertyName("medium")]
    public required OnDemandMedium Medium { get; set; }

    /// <summary>
    /// ID of an existing placement to fire. Mutually exclusive with `offerIds`; provide exactly one.
    /// </summary>
    [JsonPropertyName("placementId")]
    public string? PlacementId { get; set; }

    /// <summary>
    /// IDs of the specific offers to pin the fire to (at least one). Mutually exclusive with `placementId`; provide exactly one.
    /// </summary>
    [JsonPropertyName("offerIds")]
    public IEnumerable<string>? OfferIds { get; set; }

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
