using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Vrms.Common.Entity.Identity.License;
using Vrms.Common.Entity.Identity.Master;
using Vrms.Common.Entity.Identity.Organization;
using Vrms.Common.Entity.Identity.Session;
using Vrms.Common.Entity.Identity.UserManagement;
using Vrms.Identity.Domain.Interface;
using Vrms.Identity.Infrastructure.Persistence.Configuration;

namespace Vrms.Identity.Infrastructure.Persistence.Context;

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