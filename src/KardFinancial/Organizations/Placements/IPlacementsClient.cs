using KardFinancial;

namespace KardFinancial.Organizations;

public partial interface IPlacementsClient
{
    /// <summary>
    /// List placements belonging to the authenticated organization
    /// </summary>
    WithRawResponseTask<PlacementListResponse> ListAsync(
        string organizationId,
        ListPlacementsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Create a placement for the organization. Use type "placement" for standard placements (requires name and availableSlots), "placementPushNotification" for push-notification placements (requires name and cadence; availableSlots is automatically set to 1), "placementEmail" for email placements (requires name, cadence, and availableSlots), "placementBatchActivation" for batch-activation placements (requires name, refreshInterval, and slots), or "placementGroup" for group placements (requires name and slots).
    /// </summary>
    WithRawResponseTask<PlacementFormatUnion> CreateAsync(
        string organizationId,
        CreatePlacementRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieve a specific placement
    /// </summary>
    WithRawResponseTask<PlacementResource> GetAsync(
        string organizationId,
        string placementId,
        GetPlacementRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Replace a placement. All fields must be provided. Use type "placement", "placementPushNotification", "placementEmail", "placementBatchActivation", or "placementGroup" to set the placement kind. If the type is "placementPushNotification", availableSlots is automatically set to 1.
    /// </summary>
    WithRawResponseTask<PlacementFormatUnion> UpdateAsync(
        string organizationId,
        string placementId,
        UpdatePlacementRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Delete a placement
    /// </summary>
    WithRawResponseTask<DeleteResourceResponse> DeleteAsync(
        string organizationId,
        string placementId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Fire a one-off ad-hoc push or email notification batch for the organization without a persistent placement. Pin the audience with exactly one of `placementId` or `offerIds` (supplying both or neither is rejected). Rate limited to once per 24 hours per issuer: a request inside the window returns 429 with a `Retry-After` header indicating how many seconds to wait. On success the workflow is triggered and a 202 is returned with the recorded request id.
    /// </summary>
    WithRawResponseTask<OnDemandPlacementResponse> CreateOnDemandAsync(
        string organizationId,
        CreateOnDemandPlacementRequestBody request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
