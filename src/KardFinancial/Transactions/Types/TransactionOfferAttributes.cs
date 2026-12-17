using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using KardFinancial.Core;
using KardFinancial.Users;

namespace KardFinancial;

/// <summary>
/// The offer's own attributes, named as on the standard offer returned by Get Offers By User. Only
/// `purchaseChannel` is always present: the rest are omitted when the offer's record can no longer
/// be read. Attributes that depend on the request or the issuer (`userReward`, `assets`,
/// `websiteUrl`, `description`, `components`) are not reported here.
/// </summary>
[Serializable]
public record TransactionOfferAttributes : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The purchase channel the reward was earned through, as recorded on the match.
    /// </summary>
    [JsonPropertyName("purchaseChannel")]
    public IEnumerable<string> PurchaseChannel { get; set; } = new List<string>();

    /// <summary>
    /// Name of offer
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// Terms and conditions on offer
    /// </summary>
    [JsonPropertyName("terms")]
    public string? Terms { get; set; }

    /// <summary>
    /// Maximum times cardholder can redeem offer, if applicable
    /// </summary>
    [JsonPropertyName("maxRedemptions")]
    public int? MaxRedemptions { get; set; }

    /// <summary>
    /// Beginning date of offer (UTC)
    /// </summary>
    [JsonPropertyName("startDate")]
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// Expiration date of offer if applicable (UTC)
    /// </summary>
    [JsonPropertyName("expirationDate")]
    public DateTime? ExpirationDate { get; set; }

    /// <summary>
    /// Whether the offer is targeted to segments of cardholders
    /// </summary>
    [JsonPropertyName("isTargeted")]
    public bool? IsTargeted { get; set; }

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
