using KardFinancial.Test.Unit.MockServer;
using KardFinancial.Test.Utils;
using KardFinancial.Users;
using NUnit.Framework;

namespace KardFinancial.Test.Unit.MockServer.Users.Rewards;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class OffersTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            {
              "data": [
                {
                  "type": "standardOffer",
                  "id": "5e27318c9b346f00087fbb5c",
                  "attributes": {
                    "name": "Worlds Greatest Chicken",
                    "terms": "Worlds Greatest Chicken offers are only available within US Locations.",
                    "purchaseChannel": [
                      "INSTORE"
                    ],
                    "userReward": {
                      "type": "PERCENT",
                      "value": 5.7
                    },
                    "startDate": "2024-11-17T05:00:00.000Z",
                    "effectiveStartDate": "2024-11-17T05:00:00.000Z",
                    "expirationDate": "2025-03-17T05:00:00.000Z",
                    "minRewardAmount": {
                      "type": "CENTS",
                      "value": 500
                    },
                    "maxRewardAmount": {
                      "type": "CENTS",
                      "value": 2000
                    },
                    "minTransactionAmount": {
                      "type": "CENTS",
                      "value": 500
                    },
                    "maxTransactionAmount": {
                      "type": "CENTS",
                      "value": 10000
                    },
                    "maxRedemptions": 1,
                    "isTargeted": true,
                    "assets": [
                      {
                        "url": "http://attribution.getkard.com/logos/breakfastbunny_logo.png?eventCode=IMPRESSION&type=offerAttribution&medium=BROWSE&offerId=629fc220b7a4290009a188ec&token=eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJyZWZlcnJpbmdQYXJ0bmVyVXNlcklkIjoiNDM4MTAzIiwiaXNzdWVySWQiOiIwMDAwNDMyMSIsInR5cGUiOiJPRkZFUiIsInBheWxvYWQiOnsiand0VGltZXN0YW1wIjoiMjAyNi0wNC0yMyJ9fQ.4f9QmoGpgXVIXu9Tq8XFVcx7Rz0jptsYNYpmaIBszyc&state=eyJyYW5rIjoxLCJmaWx0ZXJzIjpbXX0%3D",
                        "alt": "",
                        "type": "IMG_VIEW"
                      },
                      {
                        "url": "https://attribution.getkard.com/public/banners/breakfast-bunny-banner.jpg?eventCode=VIEW&type=offerAttribution&medium=BROWSE&offerId=629fc220b7a4290009a188ec&token=eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJyZWZlcnJpbmdQYXJ0bmVyVXNlcklkIjoiNDM4MTAzIiwiaXNzdWVySWQiOiIwMDAwNDMyMSIsInR5cGUiOiJPRkZFUiIsInBheWxvYWQiOnsiand0VGltZXN0YW1wIjoiMjAyNi0wNC0yMyJ9fQ.4f9QmoGpgXVIXu9Tq8XFVcx7Rz0jptsYNYpmaIBszyc&state=eyJyYW5rIjoxLCJmaWx0ZXJzIjpbXX0%3D",
                        "alt": "",
                        "type": "BANNER_VIEW"
                      }
                    ],
                    "websiteUrl": "http://worldsgreatestchickent.test.com",
                    "description": "Worlds Greatest Chicken brings you the tastiest crispy, double fried spicy chicken in the world."
                  },
                  "relationships": {
                    "category": {
                      "data": [
                        {
                          "type": "category",
                          "id": "65920081b524d126068de24a"
                        },
                        {
                          "type": "category",
                          "id": "65920081b524d126068de24c"
                        }
                      ]
                    }
                  }
                }
              ],
              "included": [
                {
                  "type": "category",
                  "id": "65920081b524d126068de24a",
                  "attributes": {
                    "name": "Food & Beverage"
                  }
                },
                {
                  "type": "category",
                  "id": "65920081b524d126068de24c",
                  "attributes": {
                    "name": "Department Stores"
                  }
                }
              ],
              "links": {
                "self": "/v2/issuers/{organizationId}/users/{userId}/offers?page[size]=1?sort=-startDate",
                "next": "/v2/issuers/{organizationId}/users/{userId}/offers?page[after]=NDMyNzQyODI3OTQw&page[size]=1?&sort=-startDate"
              },
              "meta": {
                "availableCategories": [
                  {
                    "type": "category",
                    "id": "65920081b524d126068de24a",
                    "attributes": {
                      "name": "Food & Beverage"
                    }
                  },
                  {
                    "type": "category",
                    "id": "65920081b524d126068de24c",
                    "attributes": {
                      "name": "Department Stores"
                    }
                  }
                ]
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/issuers/organization-123/users/user-123/offers")
                    .WithParam("page%5Bsize%5D", "1")
                    .WithParam("sort", "-startDate")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Users.Rewards.OffersAsync(
            "organization-123",
            "user-123",
            new GetOffersByUserRequest
            {
                PageSize = 1,
                FilterIsTargeted = true,
                Sort = [OfferSortOptions.StartDateDesc],
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string mockResponse = """
            {
              "data": [
                {
                  "type": "standardOffer",
                  "id": "5e27318c9b346f00087fbb60",
                  "attributes": {
                    "name": "Coffee Corner",
                    "terms": "Coffee Corner offers are only available within US Locations.",
                    "purchaseChannel": [
                      "ONLINE"
                    ],
                    "userReward": {
                      "type": "PERCENT",
                      "value": 5
                    },
                    "assets": [],
                    "startDate": "2024-11-17T05:00:00.000Z",
                    "attribution": {
                      "isRequired": true,
                      "activationType": "ACTIVATE",
                      "invalidationInterval": "P30D"
                    },
                    "expirationDate": "2025-03-17T05:00:00.000Z",
                    "isTargeted": false
                  }
                }
              ],
              "links": {
                "self": "/v2/issuers/{organizationId}/users/{userId}/offers?page[size]=1"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/issuers/organization-123/users/user-123/offers")
                    .WithParam("page%5Bsize%5D", "1")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Users.Rewards.OffersAsync(
            "organization-123",
            "user-123",
            new GetOffersByUserRequest { PageSize = 1 }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_3()
    {
        const string mockResponse = """
            {
              "data": [
                {
                  "type": "standardOffer",
                  "id": "5e27318c9b346f00087fbb60",
                  "attributes": {
                    "name": "Coffee Corner",
                    "terms": "Coffee Corner offers are only available within US Locations.",
                    "purchaseChannel": [
                      "ONLINE"
                    ],
                    "userReward": {
                      "type": "PERCENT",
                      "value": 5
                    },
                    "assets": [],
                    "startDate": "2024-11-17T05:00:00.000Z",
                    "effectiveStartDate": "2024-12-01T14:03:11.000Z",
                    "activatedDate": "2024-12-01T14:03:11.000Z",
                    "deactivationDate": "2024-12-31T14:03:11.000Z",
                    "attribution": {
                      "isRequired": true,
                      "activationType": "ACTIVATE",
                      "invalidationInterval": "P30D",
                      "deactivationDate": "2024-12-31T14:03:11.000Z"
                    },
                    "expirationDate": "2025-03-17T05:00:00.000Z",
                    "isTargeted": false
                  }
                }
              ],
              "links": {
                "self": "/v2/issuers/{organizationId}/users/{userId}/offers?page[size]=1&filter[canRedeem]=true"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/issuers/organization-123/users/user-123/offers")
                    .WithParam("page%5Bsize%5D", "1")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Users.Rewards.OffersAsync(
            "organization-123",
            "user-123",
            new GetOffersByUserRequest { PageSize = 1, FilterCanRedeem = true }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_4()
    {
        const string mockResponse = """
            {
              "data": [
                {
                  "type": "standardOffer",
                  "id": "5e27318c9b346f00087fbb61",
                  "attributes": {
                    "name": "Garden Supply",
                    "terms": "Garden Supply offers are only available within US Locations.",
                    "purchaseChannel": [
                      "ONLINE"
                    ],
                    "userReward": {
                      "type": "PERCENT",
                      "value": 5
                    },
                    "assets": [],
                    "startDate": "2024-11-17T05:00:00.000Z",
                    "effectiveStartDate": "2024-11-20T09:30:00.000Z",
                    "activatedDate": "2024-11-20T09:30:00.000Z",
                    "attribution": {
                      "isRequired": true,
                      "activationType": "IMPRESSION"
                    },
                    "expirationDate": "2025-03-17T05:00:00.000Z",
                    "isTargeted": false
                  }
                }
              ],
              "links": {
                "self": "/v2/issuers/{organizationId}/users/{userId}/offers?page[size]=1&filter[canRedeem]=true&filter[search]=Garden"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/issuers/organization-123/users/user-123/offers")
                    .WithParam("page%5Bsize%5D", "1")
                    .WithParam("filter%5Bsearch%5D", "Garden")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Users.Rewards.OffersAsync(
            "organization-123",
            "user-123",
            new GetOffersByUserRequest
            {
                PageSize = 1,
                FilterCanRedeem = true,
                FilterSearch = "Garden",
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_5()
    {
        const string mockResponse = """
            {
              "data": [
                {
                  "type": "standardOffer",
                  "id": "5e27318c9b346f00087fbb62",
                  "attributes": {
                    "name": "Book Nook",
                    "terms": "Book Nook offers are only available within US Locations.",
                    "purchaseChannel": [
                      "ONLINE"
                    ],
                    "userReward": {
                      "type": "PERCENT",
                      "value": 5
                    },
                    "assets": [],
                    "startDate": "2024-11-17T05:00:00.000Z",
                    "effectiveStartDate": "2024-11-17T05:00:00.000Z",
                    "boostedDate": "2024-12-05T18:45:00.000Z",
                    "attribution": {
                      "isRequired": false
                    },
                    "expirationDate": "2025-03-17T05:00:00.000Z",
                    "isTargeted": false
                  }
                }
              ],
              "links": {
                "self": "/v2/issuers/{organizationId}/users/{userId}/offers?page[size]=1&filter[canRedeem]=true&filter[search]=Book"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/v2/issuers/organization-123/users/user-123/offers")
                    .WithParam("page%5Bsize%5D", "1")
                    .WithParam("filter%5Bsearch%5D", "Book")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Users.Rewards.OffersAsync(
            "organization-123",
            "user-123",
            new GetOffersByUserRequest
            {
                PageSize = 1,
                FilterCanRedeem = true,
                FilterSearch = "Book",
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
