using global::System.Text.Json.Serialization;
using KardFinancial.Core;
using KardFinancial.Users;

namespace KardFinancial.Issuers;

[Serializable]
public record ListAttributionsRequest
{
    /// <summary>
    /// Return events for this user only
    /// </summary>
    [JsonIgnore]
    public string? FilterUserId { get; set; }

    /// <summary>
    /// Return events of this attribution type only
    /// </summary>
    [JsonIgnore]
    public AttributionType? FilterType { get; set; }

    /// <summary>
    /// The offer, notification or slot ID, depending on `filter[type]`. To look up an offer, use it with `filter[type]=offerAttribution`.
    /// </summary>
    [JsonIgnore]
    public string? FilterEntityId { get; set; }

    /// <summary>
    /// Return events with any of these event codes
    /// </summary>
    [JsonIgnore]
    public IEnumerable<EventCode> FilterEventCode { get; set; } = new List<EventCode>();

    /// <summary>
    /// Return events with any of these mediums
    /// </summary>
    [JsonIgnore]
    public IEnumerable<AttributionMedium> FilterMedium { get; set; } =
        new List<AttributionMedium>();

    /// <summary>
    /// Match `state.rank`, the offer's position in the list when the event happened. Only events recorded after this endpoint launched carry `state`.
    /// </summary>
    [JsonIgnore]
    public int? FilterRank { get; set; }

    /// <summary>
    /// Match `state.placementId`. Only events recorded after this endpoint launched carry `state`.
    /// </summary>
    [JsonIgnore]
    public string? FilterPlacementId { get; set; }

    /// <summary>
    /// Return events with `eventDate` at or after this time (ISO 8601, inclusive)
    /// </summary>
    [JsonIgnore]
    public DateTime? FilterStartDate { get; set; }

    /// <summary>
    /// Return events with `eventDate` before this time (ISO 8601, exclusive)
    /// </summary>
    [JsonIgnore]
    public DateTime? FilterEndDate { get; set; }

    /// <summary>
    /// Cursor for forward pagination (next page), taken from `links.next`.
    /// </summary>
    [JsonIgnore]
    public string? PageAfter { get; set; }

    /// <summary>
    /// Cursor for backward pagination (previous page), taken from `links.prev`.
    /// </summary>
    [JsonIgnore]
    public string? PageBefore { get; set; }

    /// <summary>
    /// Number of items per page. Defaults to 10 if not specified and maximum value allowed 100 items per page.
    /// </summary>
    [JsonIgnore]
    public int? PageSize { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
