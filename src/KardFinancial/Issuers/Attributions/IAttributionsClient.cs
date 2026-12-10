using KardFinancial;

namespace KardFinancial.Issuers;

public partial interface IAttributionsClient
{
    /// <summary>
    /// Retrieve the attribution events Kard stores for transaction matching, newest `eventDate` first.
    /// These are the activations and impressions that count toward matching, plus every activate and boost
    /// sent through the CTA endpoints. It is not a log of every impression, view or click.
    ///
    /// `filter[startDate]` and `filter[endDate]` are required when `filter[userId]` is not provided, with a window of 31 days at most.
    ///
    /// <b>Required scopes:</b> `rewards/attributions.read`
    /// </summary>
    WithRawResponseTask<ListAttributionsResponse> ListAttributionsAsync(
        string organizationId,
        ListAttributionsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
