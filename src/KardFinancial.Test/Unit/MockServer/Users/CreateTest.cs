using KardFinancial;
using KardFinancial.Test.Unit.MockServer;
using KardFinancial.Test.Utils;
using NUnit.Framework;

namespace KardFinancial.Test.Unit.MockServer.Users;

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
                  "type": "user",
                  "id": "1234567890",
                  "attributes": {
                    "enrolledRewards": [
                      "CARDLINKED"
                    ],
                    "email": "user@example.com",
                    "hashedEmail": "a94a8fe5ccb19ba61c4c0873d391e987982fbbd3e2d8a5b76e45a1d4c4e2e3a1",
                    "birthYear": "1990",
                    "historicalTransactionsSent": true,
                    "phoneNumbers": [
                      {
                        "number": "+14155552671",
                        "type": "MOBILE"
                      },
                      {
                        "number": "+12125550188",
                        "type": "HOME"
                      }
                    ],
                    "postalCodes": [
                      {
                        "code": "11238",
                        "type": "PHYSICAL"
                      },
                      {
                        "code": "10028",
                        "type": "BILLING"
                      }
                    ],
                    "federatedUserId": "9876543210"
                  }
                }
              ]
            }
            """;

        const string mockResponse = """
            {
              "data": [
                {
                  "type": "user",
                  "id": "1234567890",
                  "attributes": {
                    "enrolledRewards": [
                      "CARDLINKED"
                    ],
                    "email": "user@example.com",
                    "hashedEmail": "a94a8fe5ccb19ba61c4c0873d391e987982fbbd3e2d8a5b76e45a1d4c4e2e3a1",
                    "birthYear": "1990",
                    "historicalTransactionsSent": true,
                    "phoneNumbers": [
                      {
                        "number": "+14155552671",
                        "type": "MOBILE"
                      },
                      {
                        "number": "+12125550188",
                        "type": "HOME"
                      }
                    ],
                    "postalCodes": [
                      {
                        "code": "11238",
                        "type": "PHYSICAL"
                      },
                      {
                        "code": "10028",
                        "type": "BILLING"
                      }
                    ],
                    "federatedUserId": "9876543210"
                  }
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/issuers/organization-123/users")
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

        var response = await Client.Users.CreateAsync(
            "organization-123",
            new CreateUsersObject
            {
                Data = new List<UserRequestDataUnion>()
                {
                    new UserRequestDataUnion(
                        new UserRequestDataUnion.User(
                            new UserRequestData
                            {
                                Id = "1234567890",
                                Attributes = new UserRequestAttributes
                                {
                                    EnrolledRewards = new List<EnrolledRewardsType>()
                                    {
                                        EnrolledRewardsType.Cardlinked,
                                    },
                                    Email = "user@example.com",
                                    HashedEmail =
                                        "a94a8fe5ccb19ba61c4c0873d391e987982fbbd3e2d8a5b76e45a1d4c4e2e3a1",
                                    BirthYear = "1990",
                                    HistoricalTransactionsSent = true,
                                    PhoneNumbers = new List<PhoneNumber>()
                                    {
                                        new PhoneNumber
                                        {
                                            Number = "+14155552671",
                                            Type = PhoneNumberType.Mobile,
                                        },
                                        new PhoneNumber
                                        {
                                            Number = "+12125550188",
                                            Type = PhoneNumberType.Home,
                                        },
                                    },
                                    PostalCodes = new List<PostalCode>()
                                    {
                                        new PostalCode
                                        {
                                            Code = "11238",
                                            Type = PostalCodeType.Physical,
                                        },
                                        new PostalCode
                                        {
                                            Code = "10028",
                                            Type = PostalCodeType.Billing,
                                        },
                                    },
                                    FederatedUserId = "9876543210",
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
