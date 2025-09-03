using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Vrms.Common.Entity.Customer;
using Vrms.Common.Entity.DataSync;
using Vrms.Common.Entity.Event;
using Vrms.Common.Entity.Identity.Session;
using Vrms.Common.Entity.Master;
using Vrms.Common.Entity.ResultDetail;
using Vrms.Common.Entity.Session;
using Vrms.Common.Entity.System;
using Vrms.Customer.Domain.Interface;
using Vrms.Customer.Infrastructure.Persistence.Configuration;

namespace Vrms.Customer.Infrastructure.Persistence.Context;

public class CustomerDbContext : ICustomerDbContext
{
    private readonly ILogger<CustomerDbContext> _logger;
    private readonly IMongoDatabase _mongoDatabase;
    private readonly ITenantDataService _tenantDataService;
    // private Lazy<IMongoCollection<BrandEntity>> _brandEntity;

    private Lazy<IMongoCollection<DeviceSessionEntity>> _deviceSessionEntity;
    private Lazy<IMongoCollection<DepartmentEntity>> _departmentEntity;
    private Lazy<IMongoCollection<DesignationEntity>> _designationEntity;
    private Lazy<IMongoCollection<EmployeeMasterIdentityEntity>> _employeeMasterIdentityEntity;
    private Lazy<IMongoCollection<SessionLogIdentityEntity>> _sessionLogIdentityEntity;
    private Lazy<IMongoCollection<EventEntity>> _eventEntity;
    private Lazy<IMongoCollection<EventInviteEntity>> _eventInviteEntity;
    private Lazy<IMongoCollection<EventLogEntity>> _eventLogEntity;
    private Lazy<IMongoCollection<SystemConfigEntity>> _systemConfigEntity;
    private Lazy<IMongoCollection<DataSyncEntity>> _dataSyncEntity;
    private Lazy<IMongoCollection<ResultDetailEntity>> _esultDetailEntity;
    // private Lazy<IMongoCollection<ProductEntity>> _productEntity;
    // private Lazy<IMongoCollection<ProductGroupEntity>> _productGroupEntity;
    // private Lazy<IMongoCollection<ProductHsnEntity>> _productHsnEntity;
    // private Lazy<IMongoCollection<ProductPackEntity>> _productPackEntity;
    // private Lazy<IMongoCollection<ProductStatusEntity>> _productStatusEntity;
    // private Lazy<IMongoCollection<ProductTypeEntity>> _productTypeEntity;
    // private Lazy<IMongoCollection<ProductUnitEntity>> _productUnitEntity;

    // Constructor with dependency injection
    public CustomerDbContext(
        IOptions<InventoryDatabaseConnection> inventoryDatabaseSeting,
        ITenantDataService tenantDataService,
        ILogger<CustomerDbContext> logger)
    {
        _tenantDataService = tenantDataService;
        _logger = logger;

        try
        {
            _mongoDatabase = _tenantDataService.GetDatabase(true);
            inventoryDatabaseSeting.Value.ConnectionString = _tenantDataService.GetConnectionString();
            InitializeLazyCollections(inventoryDatabaseSeting.Value);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "An error occurred while initializing the MongoDB context.");
            throw;
        }
    }

    public string? ConnectionStrings { get; set; }
    public IMongoCollection<DeviceSessionEntity> DeviceSessionEntity => _deviceSessionEntity.Value;
    public IMongoCollection<DepartmentEntity> DepartmentEntity => _departmentEntity.Value;
    public IMongoCollection<DesignationEntity> DesignationEntity => _designationEntity.Value;
    public IMongoCollection<EmployeeMasterIdentityEntity> EmployeeMasterIdentityEntity => _employeeMasterIdentityEntity.Value;
    public IMongoCollection<SessionLogIdentityEntity> SessionLogIdentityEntity => _sessionLogIdentityEntity.Value;
    public IMongoCollection<EventEntity> EventEntity => _eventEntity.Value;
    public IMongoCollection<EventInviteEntity> EventInviteEntity => _eventInviteEntity.Value;
    public IMongoCollection<EventLogEntity> EventLogEntity => _eventLogEntity.Value;
    public IMongoCollection<SystemConfigEntity> SystemConfigEntity => _systemConfigEntity.Value;
    public IMongoCollection<DataSyncEntity> DataSyncEntity => _dataSyncEntity.Value;
    public IMongoCollection<ResultDetailEntity> ResultDetailEntity => _esultDetailEntity.Value;
    // public IMongoCollection<ProductUnitEntity> ProductUnitEntity => _productUnitEntity.Value;
    // public IMongoCollection<ProductHsnEntity> ProductHsnEntity => _productHsnEntity.Value;
    // public IMongoCollection<BrandEntity> BrandEntity => _brandEntity.Value;
    // public IMongoCollection<ManufacturerEntity> ManufacturerEntity => _manufacturerEntity.Value;
    // public IMongoCollection<ProductEntity> ProductEntity => _productEntity.Value;


    // Method to initialize lazy collections
    private void InitializeLazyCollections(InventoryDatabaseConnection inventoryDatabaseSetting
    )
    {
        _deviceSessionEntity = new Lazy<IMongoCollection<DeviceSessionEntity>>(() =>
            _mongoDatabase.GetCollection<DeviceSessionEntity>(inventoryDatabaseSetting.DeviceSessionCollectionName));
        _departmentEntity = new Lazy<IMongoCollection<DepartmentEntity>>(() =>
            _mongoDatabase.GetCollection<DepartmentEntity>(inventoryDatabaseSetting.DepartmentCollectionName));
        _designationEntity = new Lazy<IMongoCollection<DesignationEntity>>(() =>
            _mongoDatabase.GetCollection<DesignationEntity>(inventoryDatabaseSetting.DesignationCollectionName));
        _employeeMasterIdentityEntity = new Lazy<IMongoCollection<EmployeeMasterIdentityEntity>>(() =>
            _mongoDatabase.GetCollection<EmployeeMasterIdentityEntity>(inventoryDatabaseSetting.EmployeeMasterCollectionName));
        _sessionLogIdentityEntity = new Lazy<IMongoCollection<SessionLogIdentityEntity>>(() =>
            _mongoDatabase.GetCollection<SessionLogIdentityEntity>(inventoryDatabaseSetting.SessionLogCollectionName));
        _eventEntity = new Lazy<IMongoCollection<EventEntity>>(() =>
            _mongoDatabase.GetCollection<EventEntity>(inventoryDatabaseSetting.EventCollectionName));
        _eventInviteEntity = new Lazy<IMongoCollection<EventInviteEntity>>(() =>
            _mongoDatabase.GetCollection<EventInviteEntity>(inventoryDatabaseSetting.EventInviteCollectionName));
        _eventLogEntity = new Lazy<IMongoCollection<EventLogEntity>>(() =>
            _mongoDatabase.GetCollection<EventLogEntity>(inventoryDatabaseSetting.EventLogCollectionName));
        _systemConfigEntity = new Lazy<IMongoCollection<SystemConfigEntity>>(() =>
            _mongoDatabase.GetCollection<SystemConfigEntity>(inventoryDatabaseSetting.SystemConfigCollectionName));
        _dataSyncEntity = new Lazy<IMongoCollection<DataSyncEntity>>(() =>
            _mongoDatabase.GetCollection<DataSyncEntity>(inventoryDatabaseSetting.DataSyncCollectionName));
        _esultDetailEntity = new Lazy<IMongoCollection<ResultDetailEntity>>(() =>
            _mongoDatabase.GetCollection<ResultDetailEntity>(inventoryDatabaseSetting.ResultCollectionName));
       
    }

    // Separation of index creation
    public void CreateIndexes()
    {
        try
        {
            // var contactCategoryIndexKeys =
            //     Builders<ContactCategoryEntity>.IndexKeys.Ascending(x => x.ContactCategoryId);
            // var contactCategoryIndexModel = new CreateIndexModel<ContactCategoryEntity>(contactCategoryIndexKeys);
            // ContactCategoryEntity.Indexes.CreateOne(contactCategoryIndexModel);
        }
        catch (MongoException ex)
        {
            _logger.LogError(ex, "An error occurred while creating indexes.");
            throw;
        }
    }
}