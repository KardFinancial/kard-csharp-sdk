using KardFinancial.Core;

namespace KardFinancial.Issuers;

public partial class IssuersClient : IIssuersClient
{
    private readonly RawClient _client;

    internal IssuersClient(RawClient client)
    {
        _client = client;
        Attributions = new AttributionsClient(_client);
    }

    public IAttributionsClient Attributions { get; }
}
