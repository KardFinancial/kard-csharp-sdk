using KardFinancial.Organizations;
using KardFinancial.Test.Unit.MockServer;
using KardFinancial.Test.Utils;
using NUnit.Framework;

namespace KardFinancial.Test.Unit.MockServer.Organizations.Placements;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CreateOnDemandTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string requestJson = """
            {
              "data": {
                "type": "placementOnDemand",
                "attributes": {
                  "medium": "push",
                  "placementId": "01961e5a-b74c-7d42-8456-d3a1f2c90e71"
                }
              }
            }
            """;

        const string mockResponse = """
            {
              "data": {
                "type": "placementOnDemand",
                "id": "01961e5a-c83d-7a11-9b2e-e7f4a6d81b34",
                "attributes": {
                  "status": "queued"
                }
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/issuers/org-123/placements/onDemand")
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

        var response = await Client.Organizations.Placements.CreateOnDemandAsync(
            "org-123",
            new CreateOnDemandPlacementRequestBody
            {
                Data = new CreateOnDemandPlacementData
                {
                    Type = "placementOnDemand",
                    Attributes = new CreateOnDemandPlacementAttributes
                    {
                        Medium = OnDemandMedium.Push,
                        PlacementId = "01961e5a-b74c-7d42-8456-d3a1f2c90e71",
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string requestJson = """
            {
              "data": {
                "type": "placementOnDemand",
                "attributes": {
                  "medium": "email",
                  "offerIds": [
                    "629fc220b7a4290009a188ec"
                  ]
                }
              }
            }
            """;

        const string mockResponse = """
            {
              "data": {
                "type": "placementOnDemand",
                "id": "01961e5a-c83d-7a11-9b2e-e7f4a6d81b34",
                "attributes": {
                  "status": "queued"
                }
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/issuers/org-123/placements/onDemand")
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

        var response = await Client.Organizations.Placements.CreateOnDemandAsync(
            "org-123",
            new CreateOnDemandPlacementRequestBody
            {
                Data = new CreateOnDemandPlacementData
                {
                    Type = "placementOnDemand",
                    Attributes = new CreateOnDemandPlacementAttributes
                    {
                        Medium = OnDemandMedium.Email,
                        OfferIds = new List<string>() { "629fc220b7a4290009a188ec" },
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
