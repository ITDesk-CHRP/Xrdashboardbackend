using MongoDB.Driver;

namespace Vrms.Licence.Domain.Interface;

public interface IMongoIdentityDbSessionService
{
        Task<IClientSessionHandle> StartDatabaseSession(CancellationToken cancellationToken);
}
