


using MongoDB.Driver;
using Vrms.Customer.Domain.Interface;

namespace Vrms.Customer.Infrastructure.Persistence.Service;

public class MongoDbSessionService : IMongoDbSessionService
{
    private readonly ICustomerDbContext _applicationDbContext;
    private readonly IMongoClient _mongoClient;

    public MongoDbSessionService(ICustomerDbContext applicationDbContext, ITenantDataService tenantDataService)
    {
        _applicationDbContext = applicationDbContext ?? throw new ArgumentNullException(nameof(applicationDbContext));

        var connectionString = tenantDataService.GetConnectionString();
        if (string.IsNullOrEmpty(connectionString))
            throw new ArgumentException("Connection string cannot be null or empty.", nameof(connectionString));

        _mongoClient = new MongoClient(connectionString);
    }

    public async Task<IClientSessionHandle> StartDatabaseSession(CancellationToken cancellationToken)
    {
        try
        {
            var session = await _mongoClient.StartSessionAsync(null, cancellationToken);
            return session;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to start a MongoDB session.", ex);
        }
    }

    public async Task<IClientSessionHandle> StartTransactionSession(CancellationToken cancellationToken,
        TransactionOptions? transactionOptions = null)
    {
        var session = await StartDatabaseSession(cancellationToken);
        session.StartTransaction(transactionOptions ?? new TransactionOptions(
            ReadConcern.Majority,
            writeConcern: WriteConcern.WMajority
        ));

        return session;
    }
}