using KardFinancial;
using KardFinancial.Notifications;
using KardFinancial.Test.Unit.MockServer;
using KardFinancial.Test.Utils;
using NUnit.Framework;

namespace KardFinancial.Test.Unit.MockServer.Notifications.Subscriptions;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CreateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "data": [
                {
                  "type": "subscription",
                  "attributes": {
                    "eventName": "earnedRewardApproved",
                    "webhookUrl": "https://webhookUrl.com/post",
                    "enabled": true
                  }
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "data": [
                {
                  "type": "subscription",
                  "id": "0193i257-014e-7dd2-9455-fb964d9c85cr",
                  "attributes": {
                    "eventName": "earnedRewardApproved",
                    "webhookUrl": "https://webhookUrl.com/post",
                    "enabled": true
                  }
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/issuers/organization-123/subscriptions")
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

        var response = await Client.Notifications.Subscriptions.CreateAsync(
            "organization-123",
            new SubscriptionRequestBody
            {
                Data = new List<SubscriptionRequestUnion>()
                {
                    new SubscriptionRequestUnion(
                        new SubscriptionRequestUnion.Subscription(
                            new SubscriptionRequest
                            {
                                Attributes = new SubscriptionRequestAttributes
                                {
                                    EventName = NotificationType.EarnedRewardApproved,
                                    WebhookUrl = "https://webhookUrl.com/post",
                                    Enabled = true,
                                },
                            }
                        )
                    ),
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
