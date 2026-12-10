using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using KardFinancial;
using KardFinancial.Core;

namespace KardFinancial.Users;

[Serializable]
public record StandardOffer : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("relationships")]
    public CategoryRelationshipObject? Relationships { get; set; }

    /// <summary>
    /// Links for the offer. Returned only when the request sets `includeWebViewLinks=true` on Get Offers By User, Get Placement Content, or Get Locations By User.
    /// </summary>
    [JsonPropertyName("links")]
    public OfferLinks? Links { get; set; }

    /// <summary>
    /// Offer ID in Kard's system
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    [JsonPropertyName("attributes")]
    public required OfferCommonFields Attributes { get; set; }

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
