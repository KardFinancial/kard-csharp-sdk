using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial;

[Serializable]
public record CreateAuditRequestBody
{
    [JsonPropertyName("data")]
    public IEnumerable<CreateAuditRequestDataUnion> Data { get; set; } =
        new List<CreateAuditRequestDataUnion>();

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
