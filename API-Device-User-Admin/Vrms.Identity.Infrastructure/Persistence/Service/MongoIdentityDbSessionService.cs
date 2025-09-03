using MongoDB.Driver;
using Vrms.Identity.Domain.Interface;

namespace Vrms.Identity.Infrastructure.Persistence.Service;
public class MongoIdentityDbSessionService(IIdentityDbContext applicationDbContext) : IMongoIdentityDbSessionService
{
    private IMongoClient CreateMongoClient()
    {
        return new MongoClient(applicationDbContext.ConnectionStrings);
    }

    public async Task<IClientSessionHandle> StartDatabaseSession(CancellationToken cancellationToken)
    {
        var client = CreateMongoClient();
        var session = await client.StartSessionAsync(null, cancellationToken);
        session.StartTransaction();
        return session;
    }
}
