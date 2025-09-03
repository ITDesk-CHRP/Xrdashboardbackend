using MongoDB.Driver;

namespace Vrms.Identity.Domain.Interface;

public interface IMongoIdentityDbSessionService
{
        Task<IClientSessionHandle> StartDatabaseSession(CancellationToken cancellationToken);
}
