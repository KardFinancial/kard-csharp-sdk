using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial;

[Serializable]
public record AttributionEventsFileAttributes : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The Files API record for this file. Dedupe on it, and use it to find the file in Get Files
    /// when you need a fresh download URL.
    /// </summary>
    [JsonPropertyName("fileId")]
    public required string FileId { get; set; }

    /// <summary>
    /// Name of the file, including its folder path.
    /// </summary>
    [JsonPropertyName("fileName")]
    public required string FileName { get; set; }

    /// <summary>
    /// Compressed size of the file in bytes.
    /// </summary>
    [JsonPropertyName("sizeBytes")]
    public required int SizeBytes { get; set; }

    /// <summary>
    /// When the file was written.
    /// </summary>
    [JsonPropertyName("lastModified")]
    public required DateTime LastModified { get; set; }

    /// <summary>
    /// Presigned GET URL for the gzipped JSON Lines file, valid for one hour. Use it exactly as returned;
    /// do not modify the URL, its query parameters or the method.
    /// </summary>
    [JsonPropertyName("downloadUrl")]
    public required string DownloadUrl { get; set; }

    /// <summary>
    /// When `downloadUrl` expires. After that, get a fresh URL through Get Files.
    /// </summary>
    [JsonPropertyName("downloadUrlExpiresAt")]
    public required DateTime DownloadUrlExpiresAt { get; set; }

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
