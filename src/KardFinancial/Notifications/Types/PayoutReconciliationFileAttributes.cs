using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial;

[Serializable]
public record PayoutReconciliationFileAttributes : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Name of the reconciliation file, with extension and no path.
    /// </summary>
    [JsonPropertyName("fileName")]
    public required string FileName { get; set; }

    /// <summary>
    /// RFC 3339 start of the reconciliation period the file covers, inclusive, in UTC.
    /// The period is the range informed when the file was uploaded, not a fixed cadence.
    /// </summary>
    [JsonPropertyName("periodStart")]
    public required string PeriodStart { get; set; }

    /// <summary>
    /// RFC 3339 end of the reconciliation period the file covers, inclusive, in UTC:
    /// the last instant covered, with millisecond precision.
    /// </summary>
    [JsonPropertyName("periodEnd")]
    public required string PeriodEnd { get; set; }

    /// <summary>
    /// Presigned GET URL for the file. Use it exactly as returned; do not modify the URL, its query parameters or the method.
    /// </summary>
    [JsonPropertyName("downloadUrl")]
    public required string DownloadUrl { get; set; }

    /// <summary>
    /// Seconds until `downloadUrl` expires (1800, 30 minutes), counted from when the notification was generated.
    /// A retried or replayed delivery may carry a value that has already run down; recover a fresh URL through Get Files.
    /// </summary>
    [JsonPropertyName("expiresIn")]
    public required int ExpiresIn { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
