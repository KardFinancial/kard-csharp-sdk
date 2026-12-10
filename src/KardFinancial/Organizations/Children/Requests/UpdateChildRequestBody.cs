using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial.Organizations;

[Serializable]
public record UpdateChildRequestBody
{
    /// <summary>
    /// Child organization data for update
    /// </summary>
    [JsonPropertyName("data")]
    public required UpdateChildRequestData Data { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
