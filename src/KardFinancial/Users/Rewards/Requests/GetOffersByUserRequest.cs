using global::System.Text.Json.Serialization;
using KardFinancial;
using KardFinancial.Core;

namespace KardFinancial.Users;

[Serializable]
public record GetOffersByUserRequest
{
    [JsonIgnore]
    public int? PageSize { get; set; }

    [JsonIgnore]
    public string? PageAfter { get; set; }

    [JsonIgnore]
    public string? PageBefore { get; set; }

    /// <summary>
    /// Case-insensitive substring search. Returns offers whose offer name or category name contains the search string.
    /// </summary>
    [JsonIgnore]
    public string? FilterSearch { get; set; }

    [JsonIgnore]
    public IEnumerable<PurchaseChannel> FilterPurchaseChannel { get; set; } =
        new List<PurchaseChannel>();

    [JsonIgnore]
    public CategoryOption? FilterCategory { get; set; }

    [JsonIgnore]
    public bool? FilterIsTargeted { get; set; }

    /// <summary>
    /// When `true`, returns only offers the user has interacted with. First come offers that require an `ACTIVATE` attribution event and that the user has activated. Then come offers that require attribution with only an `IMPRESSION` event: viewing them through this endpoint logs that impression, so they need no prior event. When `false` or omitted, no interaction filter applies.
    /// </summary>
    [JsonIgnore]
    public bool? FilterHasInteracted { get; set; }

    /// <summary>
    /// If provided, response will be sorted by the specified fields
    /// </summary>
    [JsonIgnore]
    public IEnumerable<OfferSortOptions> Sort { get; set; } = new List<OfferSortOptions>();

    /// <summary>
    /// CSV list of included resources in the response (e.g "categories"). Allowed value is `categories`.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> Include { get; set; } = new List<string>();

    /// <summary>
    /// UI component types to include in the response.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<ComponentType> SupportedComponents { get; set; } = new List<ComponentType>();

    /// <summary>
    /// When `true`, each `standardOffer` resource carries a `links.details` URL that opens that offer's details page in the Kard WebView, already authenticated for the user. Append `&source=EMAIL` (or another channel) to attribute the visit. The URL embeds a long-lived user token, so treat it as a credential: place it only in messages sent to that user.
    /// </summary>
    [JsonIgnore]
    public bool? IncludeWebViewLinks { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
