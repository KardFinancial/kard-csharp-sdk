using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial;

[Serializable]
public record CreateFileUploadRequestBody
{
    /// <summary>
    /// List of file upload requests (1–10 items per request).
    /// </summary>
    [JsonPropertyName("data")]
    public IEnumerable<CreateFileUploadData> Data { get; set; } = new List<CreateFileUploadData>();

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
