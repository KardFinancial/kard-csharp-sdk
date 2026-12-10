using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial;

/// <summary>
/// Sent once per payout reconciliation file uploaded with a period, after the file is stored and its metadata saved. Files uploaded without a period are listed by Get Files but produce no notification.
/// </summary>
[Serializable]
public record PayoutReconciliationFileData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Unique identifier for this event. Stable across retries of the same event, including a redelivered
    /// storage event. A file regenerated under the same name is a new event with a new id.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    [JsonPropertyName("attributes")]
    public required PayoutReconciliationFileAttributes Attributes { get; set; }

    [JsonPropertyName("relationships")]
    public required PayoutReconciliationFileRelationships Relationships { get; set; }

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
