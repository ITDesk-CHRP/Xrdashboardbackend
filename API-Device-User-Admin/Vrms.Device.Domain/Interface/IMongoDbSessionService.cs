using MongoDB.Driver;

namespace Vrms.Device.Domain.Interface;

public interface IMongoDbSessionService
{
    Task<IClientSessionHandle> StartDatabaseSession(CancellationToken cancellationToken);
}