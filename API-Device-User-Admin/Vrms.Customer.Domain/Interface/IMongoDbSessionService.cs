using MongoDB.Driver;

namespace Vrms.Customer.Domain.Interface;

public interface IMongoDbSessionService
{
    Task<IClientSessionHandle> StartDatabaseSession(CancellationToken cancellationToken);
}