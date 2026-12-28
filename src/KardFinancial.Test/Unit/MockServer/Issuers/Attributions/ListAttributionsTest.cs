using KardFinancial.Issuers;
using KardFinancial.Test.Unit.MockServer;
using KardFinancial.Test.Utils;
using KardFinancial.Users;
using NUnit.Framework;

namespace KardFinancial.Test.Unit.MockServer.Issuers.Attributions;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ListAttributionsTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "data": [
                {
                  "type": "offerAttribution",
                  "id": "0b9a7e1c-6f1e-4c43-9a1e-3c0f2b7d9a11",
                  "attributes": {
                    "userId": "user-123",
                    "entityId": "offer-456",
                    "eventCode": "ACTIVATE",
                    "medium": "CTA",
                    "eventDate": "2026-09-30T14:02:11.000Z",
                    "state": {
                      "rank": 3,
                      "filters": [
                        {
                          "name": "category",
                          "value": "DINING"
                        }
                      ],
                      "placementId": "placement-789",
                      "slotId": "slot-1",
                      "source": "welcome-email",
                      "channel": "mobile-app"
                    },
                    "createdAt": "2026-09-30T14:02:13.000Z"
                  },
                  "relationships": {
                    "user": {
                      "data": {
                        "type": "user",
                        "id": "user-123"
                      }
                    },
                    "offer": {
                      "data": {
                        "type": "offer",
                        "id": "offer-456"
                      }
                    }
                  }
                }
              ],
              "links": {
                "self": "/v2/issuers/organization-123/attributions?filter[userId]=user-123&page[size]=10",
                "next": "/v2/issuers/organization-123/attributions?filter[userId]=user-123&page[size]=10&page[after]=eyJ..."
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/issuers/organization-123/attributions")
                    .WithParam("filter%5BuserId%5D", "user-123")
                    .WithParam("filter%5Btype%5D", "offerAttribution")
                    .WithParam("filter%5BentityId%5D", "offer-456")
                    .WithParam("filter%5BeventCode%5D", "ACTIVATE")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Issuers.Attributions.ListAttributionsAsync(
            "organization-123",
            new ListAttributionsRequest
            {
                FilterUserId = "user-123",
                FilterType = AttributionType.OfferAttribution,
                FilterEntityId = "offer-456",
                FilterEventCode = [EventCode.Activate],
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
