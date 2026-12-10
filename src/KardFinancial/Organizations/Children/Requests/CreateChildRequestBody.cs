using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial.Organizations;

[Serializable]
public record CreateChildRequestBody
{
    /// <summary>
    /// Child organization data for creation
    /// </summary>
    [JsonPropertyName("data")]
    public required CreateChildRequestData Data { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
