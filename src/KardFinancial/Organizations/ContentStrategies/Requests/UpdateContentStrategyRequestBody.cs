using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial.Organizations;

[Serializable]
public record UpdateContentStrategyRequestBody
{
    /// <summary>
    /// Content strategy data for update
    /// </summary>
    [JsonPropertyName("data")]
    public required UpdateContentStrategyRequestData Data { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
