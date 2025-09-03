using MongoDB.Driver;

namespace Vrms.Customer.Domain.Interface;

public interface ITenantDataService
{
    // string GetTenantId();
    string? GetApiKey();
    string? GetConnectionString();
    string GetDatabase();
    IMongoDatabase GetDatabase(bool isLive);
}