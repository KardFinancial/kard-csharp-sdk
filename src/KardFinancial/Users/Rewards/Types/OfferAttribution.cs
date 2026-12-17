using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using KardFinancial;
using KardFinancial.Core;

namespace KardFinancial.Users;

[Serializable]
public record OfferAttribution : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// True when the offer requires an attribution event. With an `activationType`, the offer starts for the user only once that event happens (see `effectiveStartDate`).
    /// </summary>
    [JsonPropertyName("isRequired")]
    public required bool IsRequired { get; set; }

    /// <summary>
    /// Attribution event that activates the offer. Omitted when no event activates it.
    /// </summary>
    [JsonPropertyName("activationType")]
    public OfferActivationType? ActivationType { get; set; }

    /// <summary>
    /// ISO 8601 duration after which an activation event expires, for example `P30D`.
    /// </summary>
    [JsonPropertyName("invalidationInterval")]
    public string? InvalidationInterval { get; set; }

    /// <summary>
    /// Date the user's attribution on this offer expires (UTC): the latest still-valid activation event plus `invalidationInterval`. Same value as the offer's `deactivationDate` attribute. Omitted when the offer is not activated, has no invalidation interval, or the user's events could not be loaded.
    /// </summary>
    [JsonPropertyName("deactivationDate")]
    public DateTime? DeactivationDate { get; set; }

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
