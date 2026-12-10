using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using KardFinancial.Core;

namespace KardFinancial;

[Serializable]
public record UpdateUserRequestAttributes : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Rewards programs to enroll the user in. If an empty array is supplied, the user will not be enrolled in any programs.
    /// </summary>
    [JsonPropertyName("enrolledRewards")]
    public IEnumerable<EnrolledRewardsType> EnrolledRewards { get; set; } =
        new List<EnrolledRewardsType>();

    /// <summary>
    /// Deprecated. Use `postalCodes` instead. Zipcode of user. Cannot be sent in the same request as `postalCodes`.
    /// </summary>
    [JsonPropertyName("zipCode")]
    public string? ZipCode { get; set; }

    /// <summary>
    /// Email address of user
    /// </summary>
    [JsonPropertyName("email")]
    public string? Email { get; set; }

    /// <summary>
    /// Hashed email address of user (using SHA-256)
    /// </summary>
    [JsonPropertyName("hashedEmail")]
    public string? HashedEmail { get; set; }

    /// <summary>
    /// Deprecated. Use `phoneNumbers` instead. Phone number of user in E.164 format. Cannot be sent in the same request as `phoneNumbers`.
    /// </summary>
    [JsonPropertyName("phoneNumber")]
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Birth year of user
    /// </summary>
    [JsonPropertyName("birthYear")]
    public string? BirthYear { get; set; }

    /// <summary>
    /// Set to `true` to confirm that historical transactions have been sent for this user. This is a one-way flag: once `true` it cannot be set back to `false`, and a request attempting to do so is rejected.
    /// </summary>
    [JsonPropertyName("historicalTransactionsSent")]
    public bool? HistoricalTransactionsSent { get; set; }

    /// <summary>
    /// Phone numbers of the user, up to 10, each in E.164 format. Replaces the deprecated `phoneNumber`, which cannot be sent in the same request.
    ///
    /// `type` is optional. When it is omitted, the first untyped number becomes `MOBILE` if the list has no `MOBILE` number, and every other untyped number becomes `OTHER`. The same number may appear under different types, but not twice under the same type.
    ///
    /// Sending the list replaces every phone number on file: omit it to leave them unchanged, or send `[]` to remove them all.
    /// </summary>
    [JsonPropertyName("phoneNumbers")]
    public IEnumerable<PhoneNumber>? PhoneNumbers { get; set; }

    /// <summary>
    /// Postal codes of the user, up to 10, each 5 digits. Replaces the deprecated `zipCode`, which cannot be sent in the same request. When a user has both, `postalCodes` takes precedence.
    ///
    /// `type` is optional. When it is omitted, the first untyped code becomes `PHYSICAL` if the list has no `PHYSICAL` code, and every other untyped code becomes `OTHER`. The same code may appear under different types, but not twice under the same type.
    ///
    /// Sending the list replaces every postal code on file: omit it to leave them unchanged, or send `[]` to remove them all.
    /// </summary>
    [JsonPropertyName("postalCodes")]
    public IEnumerable<PostalCode>? PostalCodes { get; set; }

    /// <summary>
    /// The id the parent organization uses for this user, when it differs from `id` (for example, a federated parent's customer ID on a child program's user). Not unique: several users can share one value. Omit on update to leave it unchanged.
    /// </summary>
    [JsonPropertyName("federatedUserId")]
    public string? FederatedUserId { get; set; }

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
