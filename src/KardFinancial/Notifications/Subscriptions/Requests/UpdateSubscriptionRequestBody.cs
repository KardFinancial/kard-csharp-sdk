using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial.Notifications;

[Serializable]
public record UpdateSubscriptionRequestBody
{
    [JsonPropertyName("data")]
    public required UpdateSubscriptionRequestUnion Data { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
