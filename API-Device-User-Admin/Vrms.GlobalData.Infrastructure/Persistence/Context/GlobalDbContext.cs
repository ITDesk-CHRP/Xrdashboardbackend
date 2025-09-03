using Avinyacrm.GlobalData.Domain.Interface;
using Avinyacrm.GlobalData.Infrastructure.Persistence.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Vrms.GlobalData.Domain.Entities.File;
using Vrms.GlobalData.Domain.Entities.PinCode;

namespace Avinyacrm.GlobalData.Infrastructure.Persistence.Context;

public class GlobalDbContext : IGlobalDbContext
{
    private readonly ILogger<GlobalDbContext> _logger;
    private readonly IMongoDatabase _mongoDatabase;


    // Constructor with dependency injection
    public GlobalDbContext(
        IOptions<GlobalDatabaseConnection> globalDatabaseConnection)
    {
        try
        {
            var mongoClient = new MongoClient(globalDatabaseConnection.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(globalDatabaseConnection.Value.DatabaseName);
            InitializeCollections(mongoDatabase, globalDatabaseConnection.Value);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "An error occurred while initializing the MongoDB context.");
            throw;
        }
    }

    public IMongoCollection<PincodeEntity> PincodeEntity { get; set; }
    public IMongoCollection<DocumentTypeEntity> DocumentTypeEntity { get; set; }

    public string? ConnectionStrings { get; set; }


    // Method to initialize lazy collections
    private void InitializeCollections(IMongoDatabase mongoDatabase, GlobalDatabaseConnection mongoDatabaseSettings)
    {
        ConnectionStrings = mongoDatabaseSettings.ConnectionString;
        PincodeEntity = mongoDatabase.GetCollection<PincodeEntity>(mongoDatabaseSettings.PincodeCollectionName);
        DocumentTypeEntity =
            mongoDatabase.GetCollection<DocumentTypeEntity>(mongoDatabaseSettings.DocumentTypeCollectionName);
    }

    // Separation of index creation
    // public void CreateIndexes()
    // {
    //     try
    //     {
    //         var contactCategoryIndexKeys =
    //             Builders<ContactCategoryEntity>.IndexKeys.Ascending(x => x.ContactCategoryId);
    //         var contactCategoryIndexModel = new CreateIndexModel<ContactCategoryEntity>(contactCategoryIndexKeys);
    //         ContactCategoryEntity.Indexes.CreateOne(contactCategoryIndexModel);
    //     }
    //     catch (MongoException ex)
    //     {
    //         _logger.LogError(ex, "An error occurred while creating indexes.");
    //         throw;
    //     }
    // }
}