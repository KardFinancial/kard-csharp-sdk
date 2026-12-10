using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial.Notifications;

[Serializable]
public record SubscriptionRequestBody
{
    [JsonPropertyName("data")]
    public IEnumerable<SubscriptionRequestUnion> Data { get; set; } =
        new List<SubscriptionRequestUnion>();

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
