// using Avinyacrm.Contact.Domain.Interface;
// using MongoDB.Driver;
//
// namespace Avinyacrm.Contact.Application.Services;
//
// public class MongoDbSessionService(IContactDbContext applicationDbContext)
// {
//     private IMongoClient CreateMongoClient()
//     {
//         return new MongoClient(applicationDbContext.ConnectionStrings);
//     }
//
//     public async Task<IClientSessionHandle> StartDatabaseSession(CancellationToken cancellationToken)
//     {
//         var client = CreateMongoClient();
//         var session = await client.StartSessionAsync(null,cancellationToken);
//         session.StartTransaction();
//         return session;
//     }
// }

using MongoDB.Driver;

namespace Vrms.Licence.Infrastructure.Persistence.Service;
public class MongoDbSessionService(IContactDbContext applicationDbContext, ITenantDataService tenantDataService) : IMongoDbSessionService
{
    private IMongoClient CreateMongoClient()
    {
        return new MongoClient(tenantDataService.GetConnectionString());
    }

    public async Task<IClientSessionHandle> StartDatabaseSession(CancellationToken cancellationToken)
    {
        var client = CreateMongoClient();
        var session = await client.StartSessionAsync(null, cancellationToken);
        session.StartTransaction();
        return session;
    }
}
