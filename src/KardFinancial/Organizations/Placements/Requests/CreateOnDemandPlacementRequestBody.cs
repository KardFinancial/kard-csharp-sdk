using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial.Organizations;

[Serializable]
public record CreateOnDemandPlacementRequestBody
{
    /// <summary>
    /// On-demand placement fire parameters
    /// </summary>
    [JsonPropertyName("data")]
    public required CreateOnDemandPlacementData Data { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
