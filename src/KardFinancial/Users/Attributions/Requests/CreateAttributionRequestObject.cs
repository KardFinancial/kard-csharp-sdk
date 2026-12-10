using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial.Users;

[Serializable]
public record CreateAttributionRequestObject
{
    /// <summary>
    /// Discriminated union representing the request body for submitting attribution events.
    /// Use `type` to distinguish between the two:
    /// - `offerAttribution`: Events related to viewing or interacting with an offer.
    /// - `notificationAttribution`: Events related to viewing or interacting with a notification.
    /// </summary>
    [JsonPropertyName("data")]
    public IEnumerable<CreateAttributionRequestUnion> Data { get; set; } =
        new List<CreateAttributionRequestUnion>();

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
