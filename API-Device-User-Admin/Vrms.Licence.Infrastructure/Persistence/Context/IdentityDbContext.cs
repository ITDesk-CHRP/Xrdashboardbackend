using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Vrms.Common.Entity.Contact.Address;
using Vrms.Common.Entity.Identity.DeviceManager;
using Vrms.Common.Entity.Identity.FileManager;
using Vrms.Common.Entity.Identity.License;
using Vrms.Common.Entity.Identity.Master;
using Vrms.Common.Entity.Identity.Organization;
using Vrms.Common.Entity.Identity.Session;
using Vrms.Common.Entity.Identity.UserManagement;
using Vrms.Licence.Domain.Interface;
using Vrms.Licence.Infrastructure.Persistence.Configuration;

namespace Vrms.Licence.Infrastructure.Persistence.Context;

public class IdentityDbContext : IIdentityDbContext
{
    public IdentityDbContext(IOptions<IdentityDatabaseConnection> mongoDatabaseSettings)
    {
        try
        {
            var mongoClient = new MongoClient(mongoDatabaseSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDatabaseSettings.Value.DatabaseName);
            InitializeCollections(mongoDatabase, mongoDatabaseSettings.Value);
            // CreateIndexes();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public IMongoCollection<OrganizationMappingIdentityEntity> OrganizationMappingIdentityEntity { get; set; }
    public IMongoCollection<OrganizationIdentityEntity> OrganizationIdentityEntity { get; set; }

    public string ConnectionStrings { get; set; }

    // public IMongoCollection<TenantProfileEntity> TenantProfileEntity { get; set; }

    public IMongoCollection<LicenceIdentityEntity> LicenceIdentityEntity { get; set; }
    public IMongoCollection<RoleIdentityEntity> RoleIdentityEntity { get; set; }

    public IMongoCollection<UserMasterIdentityEntity> UserMasterIdentityEntity { get; set; }
    public IMongoCollection<SessionLogIdentityEntity> SessionLogIdentityEntity { get; set; }
    public IMongoCollection<SubscribeIdentityProductDetailEntity> SubscribeIdentityProductDetailEntity { get; set; }
    public IMongoCollection<ProductMasterIdentityEntity> ProductMasterIdentityEntity { get; set; }
    public IMongoCollection<PasswordChangeLogIdentityEntity> PasswordChangeLogIdentityEntity { get; set; }
    public IMongoCollection<AddressEntity> AddressEntity { get; set; }
    public IMongoCollection<FileEntity> FileEntity { get; set; }
    public IMongoCollection<FileMappingEntity> FileMappingEntity { get; set; }
    public IMongoCollection<DeviceManagerEntity> DeviceManagerEntity { get; set; }

    private void InitializeCollections(IMongoDatabase mongoDatabase, IdentityDatabaseConnection mongoDatabaseSettings)
    {
        try
        {
            ConnectionStrings = mongoDatabaseSettings.ConnectionString;
            // TenantProfileEntity =
            //     mongoDatabase.GetCollection<TenantProfileEntity>(mongoDatabaseSettings.TenantProfileCollectionName);
            RoleIdentityEntity =
                mongoDatabase.GetCollection<RoleIdentityEntity>(mongoDatabaseSettings.RoleIdentityCollectionName);
            UserMasterIdentityEntity =
                mongoDatabase.GetCollection<UserMasterIdentityEntity>(mongoDatabaseSettings
                    .UserMasterIdentityCollectionName);
            OrganizationIdentityEntity =
                mongoDatabase.GetCollection<OrganizationIdentityEntity>(mongoDatabaseSettings
                    .OrganizationIdentityCollectionName);
            OrganizationMappingIdentityEntity =
                mongoDatabase.GetCollection<OrganizationMappingIdentityEntity>(mongoDatabaseSettings
                    .OrganizationMappingIdentityCollectionName);
            SessionLogIdentityEntity =
                mongoDatabase.GetCollection<SessionLogIdentityEntity>(mongoDatabaseSettings
                    .SessionLogIdentityCollectionName);
            LicenceIdentityEntity =
                mongoDatabase.GetCollection<LicenceIdentityEntity>(mongoDatabaseSettings
                    .LicenceIdentityCollectionName);
            SubscribeIdentityProductDetailEntity =
                mongoDatabase.GetCollection<SubscribeIdentityProductDetailEntity>(mongoDatabaseSettings
                    .SubscribeIdentityProductDetailCollectionName);
            ProductMasterIdentityEntity =
                mongoDatabase.GetCollection<ProductMasterIdentityEntity>(mongoDatabaseSettings
                    .ProductMasterIdentityCollectionName);
            PasswordChangeLogIdentityEntity =
                mongoDatabase.GetCollection<PasswordChangeLogIdentityEntity>(mongoDatabaseSettings
                    .PasswordChangeLogIdentityCollectionName);
            AddressEntity =
                mongoDatabase.GetCollection<AddressEntity>(mongoDatabaseSettings
                    .AddressEntityCollectionName);
            FileEntity =
                mongoDatabase.GetCollection<FileEntity>(mongoDatabaseSettings
                    .FileEntityCollectionName);
            FileMappingEntity =
                mongoDatabase.GetCollection<FileMappingEntity>(mongoDatabaseSettings
                    .FileMappingEntityCollectionName);
            DeviceManagerEntity =
                mongoDatabase.GetCollection<DeviceManagerEntity>(mongoDatabaseSettings
                    .DeviceManagerEntityCollectionName);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    private void CreateIndexes()
    {
        // var budgetIndexKeys = Builders<CrmMstBudgetEntity>.IndexKeys.Ascending(x => x.BudgetCode);
        // var budgetIndexModel = new CreateIndexModel<CrmMstBudgetEntity>(budgetIndexKeys);
        // CrmMstBudget.Indexes.CreateOne(budgetIndexModel);

        // var businessTradeIndexKeys = Builders<CrmMstBusinessTradeEntity>.IndexKeys.Ascending(x => x.BusinessTradeId);
        // var businessTradeIndexModel = new CreateIndexModel<CrmMstBusinessTradeEntity>(businessTradeIndexKeys);
        // var businessUniqKeys = Builders<CrmMstBusinessTradeEntity>.IndexKeys.Ascending(x => x.BusinessTrade);
        // var businessUniqIndexModel = new CreateIndexModel<CrmMstBusinessTradeEntity>(businessUniqKeys, new CreateIndexOptions { Unique = true });
        // CrmMstBusinessTrade.Indexes.CreateMany(new[] { businessTradeIndexModel, businessUniqIndexModel });
    }
}