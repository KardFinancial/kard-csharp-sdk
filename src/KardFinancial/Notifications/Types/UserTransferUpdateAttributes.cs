using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial;

[Serializable]
public record UserTransferUpdateAttributes : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The final status of the transfer
    /// </summary>
    [JsonPropertyName("status")]
    public required UserTransferUpdateStatus Status { get; set; }

    /// <summary>
    /// Child organization the user moved from
    /// </summary>
    [JsonPropertyName("originatingIssuerId")]
    public required string OriginatingIssuerId { get; set; }

    /// <summary>
    /// Child organization the user moved to
    /// </summary>
    [JsonPropertyName("destinationIssuerId")]
    public required string DestinationIssuerId { get; set; }

    /// <summary>
    /// When the transfer reached `COMPLETED` or `FAILED`
    /// </summary>
    [JsonPropertyName("completedAt")]
    public required DateTime CompletedAt { get; set; }

    /// <summary>
    /// Why the transfer failed. Only set when `status` is `FAILED`.
    /// </summary>
    [JsonPropertyName("failureReason")]
    public string? FailureReason { get; set; }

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
