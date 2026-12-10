using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial.Organizations;

[Serializable]
public record UpdatePlacementRequestBody
{
    /// <summary>
    /// Placement data for update
    /// </summary>
    [JsonPropertyName("data")]
    public required UpdatePlacementDataUnion Data { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
