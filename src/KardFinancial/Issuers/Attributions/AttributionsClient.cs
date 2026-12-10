using global::System.Text.Json;
using KardFinancial;
using KardFinancial.Core;

namespace KardFinancial.Issuers;

public partial class AttributionsClient : IAttributionsClient
{
    private readonly RawClient _client;

    internal AttributionsClient(RawClient client)
    {
        _client = client;
    }

    private async Task<WithRawResponse<ListAttributionsResponse>> ListAttributionsAsyncCore(
        string organizationId,
        ListAttributionsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _queryString = new KardFinancial.Core.QueryStringBuilder.Builder(capacity: 12)
            .Add("filter[userId]", request.FilterUserId)
            .Add("filter[type]", request.FilterType)
            .Add("filter[entityId]", request.FilterEntityId)
            .Add("filter[eventCode]", request.FilterEventCode)
            .Add("filter[medium]", request.FilterMedium)
            .Add("filter[rank]", request.FilterRank)
            .Add("filter[placementId]", request.FilterPlacementId)
            .Add("filter[startDate]", request.FilterStartDate)
            .Add("filter[endDate]", request.FilterEndDate)
            .Add("page[after]", request.PageAfter)
            .Add("page[before]", request.PageBefore)
            .Add("page[size]", request.PageSize)
            .MergeAdditional(options?.AdditionalQueryParameters)
            .Build();
        var _headers = await new KardFinancial.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    Method = HttpMethod.Get,
                    Path = string.Format(
                        "v2/issuers/{0}/attributions",
                        ValueConvert.ToPathParameterString(organizationId)
                    ),
                    QueryString = _queryString,
                    Headers = _headers,
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                var responseData = JsonUtils.Deserialize<ListAttributionsResponse>(responseBody)!;
                return new WithRawResponse<ListAttributionsResponse>()
                {
                    Data = responseData,
                    RawResponse = new RawResponse()
                    {
                        StatusCode = response.Raw.StatusCode,
                        Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                        Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                    },
                };
            }
            catch (JsonException e)
            {
                throw new KardApiException(
                    "Failed to deserialize response",
                    response.StatusCode,
                    responseBody,
                    e
                );
            }
        }
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                switch (response.StatusCode)
                {
                    case 400:
                        throw new BadRequestError(
                            JsonUtils.Deserialize<ErrorResponse>(responseBody)
                        );
                    case 401:
                        throw new UnauthorizedError(
                            JsonUtils.Deserialize<ErrorResponse>(responseBody)
                        );
                    case 429:
                        throw new TooManyRequestsError(
                            JsonUtils.Deserialize<ErrorResponse>(responseBody)
                        );
                    case 500:
                        throw new InternalServerError(
                            JsonUtils.Deserialize<ErrorResponse>(responseBody)
                        );
                }
            }
            catch (JsonException)
            {
                // unable to map error response, throwing generic error
            }
            throw new KardApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody
            );
        }
    }

    /// <summary>
    /// Retrieve the attribution events Kard stores for transaction matching, newest `eventDate` first.
    /// These are the activations and impressions that count toward matching, plus every activate and boost
    /// sent through the CTA endpoints. It is not a log of every impression, view or click.
    ///
    /// `filter[startDate]` and `filter[endDate]` are required when `filter[userId]` is not provided, with a window of 31 days at most.
    ///
    /// <b>Required scopes:</b> `rewards/attributions.read`
    /// </summary>
    /// <example><code>
    /// await client.Issuers.Attributions.ListAttributionsAsync(
    ///     "organization-123",
    ///     new ListAttributionsRequest
    ///     {
    ///         FilterUserId = "user-123",
    ///         FilterType = AttributionType.OfferAttribution,
    ///         FilterEntityId = "offer-456",
    ///         FilterEventCode = [EventCode.Activate],
    ///     }
    /// );
    /// </code></example>
    public WithRawResponseTask<ListAttributionsResponse> ListAttributionsAsync(
        string organizationId,
        ListAttributionsRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask<ListAttributionsResponse>(
            ListAttributionsAsyncCore(organizationId, request, options, cancellationToken)
        );
    }
}
