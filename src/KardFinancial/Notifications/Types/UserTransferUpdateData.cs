using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial;

/// <summary>
/// Sent to the parent organization once, when a user transfer reaches `COMPLETED` or `FAILED`.
/// Child organizations don't receive it.
/// </summary>
[Serializable]
public record UserTransferUpdateData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The transfer ID. Dedupe on it together with `status`.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    [JsonPropertyName("attributes")]
    public required UserTransferUpdateAttributes Attributes { get; set; }

    [JsonPropertyName("relationships")]
    public required UserTransferUpdateRelationships Relationships { get; set; }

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
