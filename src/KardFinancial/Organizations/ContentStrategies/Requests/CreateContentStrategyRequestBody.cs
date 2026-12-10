using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial.Organizations;

[Serializable]
public record CreateContentStrategyRequestBody
{
    /// <summary>
    /// Content strategy data for creation
    /// </summary>
    [JsonPropertyName("data")]
    public required CreateContentStrategyRequestData Data { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
