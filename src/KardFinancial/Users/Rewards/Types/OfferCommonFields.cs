using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using KardFinancial;
using KardFinancial.Core;

namespace KardFinancial.Users;

[Serializable]
public record OfferCommonFields : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Terms and conditions on offer
    /// </summary>
    [JsonPropertyName("terms")]
    public required string Terms { get; set; }

    /// <summary>
    /// Maximum times cardholder can redeem offer, if applicable
    /// </summary>
    [JsonPropertyName("maxRedemptions")]
    public int? MaxRedemptions { get; set; }

    /// <summary>
    /// Name of offer
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    [JsonPropertyName("purchaseChannel")]
    public IEnumerable<PurchaseChannel> PurchaseChannel { get; set; } = new List<PurchaseChannel>();

    [JsonPropertyName("userReward")]
    public required Commission UserReward { get; set; }

    /// <summary>
    /// Assets associated with offer
    /// </summary>
    [JsonPropertyName("assets")]
    public IEnumerable<Asset> Assets { get; set; } = new List<Asset>();

    /// <summary>
    /// Beginning date of offer (UTC)
    /// </summary>
    [JsonPropertyName("startDate")]
    public required DateTime StartDate { get; set; }

    /// <summary>
    /// Date the offer starts for this user (UTC). Equals `startDate` unless the offer requires an `ACTIVATE` or `IMPRESSION` attribution event (see `attribution`). For such an offer it is `null` until the user has that event, then the later of `startDate` and `activatedDate`. Omitted when the user's attribution events could not be loaded for an offer that requires one.
    /// </summary>
    [JsonPropertyName("effectiveStartDate")]
    public DateTime? EffectiveStartDate { get; set; }

    /// <summary>
    /// Date of the user's earliest still-valid attribution event matching `attribution.activationType` (UTC). Omitted when the user has no such event, the offer has no `activationType`, or the events could not be loaded. `VIEW` events never count.
    /// </summary>
    [JsonPropertyName("activatedDate")]
    public DateTime? ActivatedDate { get; set; }

    /// <summary>
    /// Date of the user's earliest still-valid `BOOST` attribution event (UTC), for offers boosted by a `BOOST` event. Omitted when the user has no such event or the events could not be loaded.
    /// </summary>
    [JsonPropertyName("boostedDate")]
    public DateTime? BoostedDate { get; set; }

    /// <summary>
    /// Date the user's activation expires (UTC): the latest still-valid activation event plus `attribution.invalidationInterval`. Omitted when the offer is not activated, has no invalidation interval, or the events could not be loaded.
    /// </summary>
    [JsonPropertyName("deactivationDate")]
    public DateTime? DeactivationDate { get; set; }

    /// <summary>
    /// How the offer uses attribution events. Omitted when the offer has no attribution configuration.
    /// </summary>
    [JsonPropertyName("attribution")]
    public OfferAttribution? Attribution { get; set; }

    /// <summary>
    /// Expiration date of offer if applicable (UTC)
    /// </summary>
    [JsonPropertyName("expirationDate")]
    public required DateTime ExpirationDate { get; set; }

    /// <summary>
    /// True returns only targeted offers, false returns only non-targeted offers
    /// </summary>
    [JsonPropertyName("isTargeted")]
    public required bool IsTargeted { get; set; }

    /// <summary>
    /// Minimum Transaction Amount required to redeem offer, if available on offer
    /// </summary>
    [JsonPropertyName("minTransactionAmount")]
    public Amount? MinTransactionAmount { get; set; }

    /// <summary>
    /// Maximum Transaction Amount allowed to redeem offer, if available on offer
    /// </summary>
    [JsonPropertyName("maxTransactionAmount")]
    public Amount? MaxTransactionAmount { get; set; }

    /// <summary>
    /// Minimum Reward Amount, if available on offer
    /// </summary>
    [JsonPropertyName("minRewardAmount")]
    public Amount? MinRewardAmount { get; set; }

    /// <summary>
    /// Maximum Reward Amount, if available on offer
    /// </summary>
    [JsonPropertyName("maxRewardAmount")]
    public Amount? MaxRewardAmount { get; set; }

    /// <summary>
    /// URL to the website of the offer provider
    /// </summary>
    [JsonPropertyName("websiteUrl")]
    public string? WebsiteUrl { get; set; }

    /// <summary>
    /// Description of the offer
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// UI component data for the offer, returned when supportedComponents query parameter is provided
    /// </summary>
    [JsonPropertyName("components")]
    public OfferComponents? Components { get; set; }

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
