using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial;

[Serializable]
public record FraudulentTransactionRequestBody
{
    /// <summary>
    /// List of fraudulent transactions to report
    /// </summary>
    [JsonPropertyName("data")]
    public IEnumerable<FraudulentTransactionData> Data { get; set; } =
        new List<FraudulentTransactionData>();

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
