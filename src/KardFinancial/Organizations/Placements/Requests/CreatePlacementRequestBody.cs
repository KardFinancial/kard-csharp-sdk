using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial.Organizations;

[Serializable]
public record CreatePlacementRequestBody
{
    /// <summary>
    /// Placement data for creation
    /// </summary>
    [JsonPropertyName("data")]
    public required CreatePlacementDataUnion Data { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
