using MongoDB.Driver;
using Vrms.Customer.Domain.Interface;

namespace Vrms.Customer.Infrastructure.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly IMongoClient _client;
    private readonly IClientSessionHandle _session;

    public UnitOfWork(IMongoClient client)
    {
        _client = client;
        _session = _client.StartSession();
        _session.StartTransaction();
    }

    public void Commit()
    {
        _session.CommitTransaction();
    }

    public async Task CommitAsync()
    {
        await _session.CommitTransactionAsync();
    }

    public void Abort()
    {
        _session.AbortTransaction();
    }

    public async Task AbortAsync()
    {
        await _session.AbortTransactionAsync();
    }

    public void Dispose()
    {
        _session?.Dispose();
    }
}