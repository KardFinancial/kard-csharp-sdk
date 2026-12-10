using KardFinancial.Organizations;
using KardFinancial.Test.Unit.MockServer;
using KardFinancial.Test.Utils;
using NUnit.Framework;

namespace KardFinancial.Test.Unit.MockServer.Organizations.Children;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class UpdateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "data": {
                "type": "organization",
                "attributes": {}
              }
            }
            """;

        const string mockResponse = """
            {
              "type": "organization",
              "id": "id",
              "attributes": {
                "name": "name",
                "externalId": "externalId",
                "bins": [
                  "bins"
                ]
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/issuers/organizationId/children/childId")
                    .WithHeader("Content-Type", "application/json")
                    .UsingPatch()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Organizations.Children.UpdateAsync(
            "organizationId",
            "childId",
            new UpdateChildRequestBody
            {
                Data = new UpdateChildRequestData
                {
                    Type = "organization",
                    Attributes = new UpdateChildAttributes(),
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
