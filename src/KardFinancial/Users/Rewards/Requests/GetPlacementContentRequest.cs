using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial.Users;

[Serializable]
public record GetPlacementContentRequest
{
    /// <summary>
    /// CSV list of included resources in the response (e.g "categories"). Allowed value is `categories`. Only applies to standard placements (those returning `standardOffer` resources).
    /// </summary>
    [JsonIgnore]
    public IEnumerable<string> Include { get; set; } = new List<string>();

    /// <summary>
    /// UI component types to include in the response.
    /// </summary>
    [JsonIgnore]
    public IEnumerable<ComponentType> SupportedComponents { get; set; } = new List<ComponentType>();

    /// <summary>
    /// When `true`, each `standardOffer` resource carries a `links.details` URL that opens that offer's details page in the Kard WebView, already authenticated for the user. This covers offers in `data` for standard, email, and push placements, and offers inside each `placementBatch` slot. Append `&source=EMAIL` (or another channel) to attribute the visit. The URL embeds a long-lived user token, so treat it as a credential: place it only in messages sent to that user.
    /// </summary>
    [JsonIgnore]
    public bool? IncludeWebViewLinks { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
