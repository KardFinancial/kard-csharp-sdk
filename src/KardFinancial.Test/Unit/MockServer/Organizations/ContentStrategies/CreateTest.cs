using KardFinancial;
using KardFinancial.Organizations;
using KardFinancial.Test.Unit.MockServer;
using KardFinancial.Test.Utils;
using NUnit.Framework;

namespace KardFinancial.Test.Unit.MockServer.Organizations.ContentStrategies;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CreateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "data": {
                "type": "contentStrategy",
                "attributes": {
                  "name": "Featured Travel",
                  "sort": "HIGHEST_CASHBACK",
                  "filters": {
                    "merchants": [
                      "merchant-123"
                    ],
                    "offerFeatures": [
                      "INTERACTIVE"
                    ]
                  },
                  "categories": [
                    "Travel"
                  ],
                  "categoryExclusions": [
                    "Gas"
                  ],
                  "merchantExclusions": [
                    "merchant-abc"
                  ]
                }
              }
            }
            """;

        const string mockResponse = """
            {
              "type": "contentStrategy",
              "id": "01961e5a-b74c-7d42-8456-d3a1f2c90e71",
              "attributes": {
                "name": "Featured Travel",
                "organizationId": "org-123",
                "sort": "HIGHEST_CASHBACK",
                "filters": {
                  "merchants": [
                    "merchant-123"
                  ],
                  "offerFeatures": [
                    "INTERACTIVE"
                  ]
                },
                "categories": [
                  "Travel"
                ],
                "categoryExclusions": [
                  "Gas"
                ],
                "merchantExclusions": [
                  "merchant-abc"
                ]
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/issuers/org-123/contentStrategies")
                    .WithHeader("Content-Type", "application/json")
                    .UsingPost()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Organizations.ContentStrategies.CreateAsync(
            "org-123",
            new CreateContentStrategyRequestBody
            {
                Data = new CreateContentStrategyRequestData
                {
                    Type = "contentStrategy",
                    Attributes = new CreateContentStrategyAttributes
                    {
                        Name = "Featured Travel",
                        Sort = ContentStrategySort.HighestCashback,
                        Filters = new ContentStrategyFilters
                        {
                            Merchants = new List<string>() { "merchant-123" },
                            OfferFeatures = new List<OfferFeatures>() { OfferFeatures.Interactive },
                        },
                        Categories = new List<CategoryOption>() { CategoryOption.Travel },
                        CategoryExclusions = new List<CategoryOption>() { CategoryOption.Gas },
                        MerchantExclusions = new List<string>() { "merchant-abc" },
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
