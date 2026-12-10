using KardFinancial.Issuers;

namespace KardFinancial;

public partial interface IKardClient
{
    public IAuthClient Auth { get; }
    public IFilesClient Files { get; }
    public IOrganizationsClient Organizations { get; }
    public IPingClient Ping { get; }
    public ITransactionsClient Transactions { get; }
    public IUsersClient Users { get; }
    public INotificationsClient Notifications { get; }
    public IIssuersClient Issuers { get; }
}
