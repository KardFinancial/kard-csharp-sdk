namespace KardFinancial.Issuers;

public partial interface IIssuersClient
{
    public IAttributionsClient Attributions { get; }
}
