using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Vrms.Common.Entity.Customer;
using Vrms.Common.Entity.DataSync;
using Vrms.Common.Entity.Event;
using Vrms.Common.Entity.Identity.Session;
using Vrms.Common.Entity.Master;
using Vrms.Common.Entity.Session;
using Vrms.Common.Entity.System;
using Vrms.Device.Domain.Interface;
using Vrms.Device.Infrastructure.Persistence.Configuration;

namespace Vrms.Device.Infrastructure.Persistence.Context;

public class DeviceDbContext : IDeviceDbContext
{
    private readonly ILogger<DeviceDbContext> _logger;
    private readonly IMongoDatabase _mongoDatabase;
    private readonly ITenantDataService _tenantDataService;
    // private Lazy<IMongoCollection<BrandEntity>> _brandEntity;

    private Lazy<IMongoCollection<DeviceSessionEntity>> _deviceSessionEntity;
    private Lazy<IMongoCollection<EmployeeMasterIdentityEntity>> _employeeMasterIdentityEntity;
    private Lazy<IMongoCollection<SessionLogIdentityEntity>> _sessionLogIdentityEntity;
    private Lazy<IMongoCollection<DepartmentEntity>> _departmentEntity;
    private Lazy<IMongoCollection<DesignationEntity>> _designationEntity;
    private Lazy<IMongoCollection<AppConfigEntity>> _appConfigEntity;
    private Lazy<IMongoCollection<DataSyncEntity>> _dataSyncEntity;
    private Lazy<IMongoCollection<EventEntity>> _eventEntity;
    private Lazy<IMongoCollection<EventInviteEntity>> _eventInviteEntity;
    private Lazy<IMongoCollection<EventLogEntity>> _eventLogEntity;
    private Lazy<IMongoCollection<SystemConfigEntity>> _systemConfigEntity;
    private Lazy<IMongoCollection<MobileAppConfigEntity>> _mobileAppConfigEntity;
    
   

    // Constructor with dependency injection
    public DeviceDbContext(
        IOptions<DeviceDatabaseConnection> inventoryDatabaseSeting,
        ITenantDataService tenantDataService,
        ILogger<DeviceDbContext> logger)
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
    public IMongoCollection<EmployeeMasterIdentityEntity> EmployeeMasterIdentityEntity => _employeeMasterIdentityEntity.Value;
    public IMongoCollection<SessionLogIdentityEntity> SessionLogIdentityEntity => _sessionLogIdentityEntity.Value;
    public IMongoCollection<DepartmentEntity> DepartmentEntity => _departmentEntity.Value;
    public IMongoCollection<DesignationEntity> DesignationEntity => _designationEntity.Value;
    public IMongoCollection<AppConfigEntity> AppConfigEntity => _appConfigEntity.Value;
    public IMongoCollection<DataSyncEntity> DataSyncEntity => _dataSyncEntity.Value;
    public IMongoCollection<EventEntity> EventEntity => _eventEntity.Value;
    public IMongoCollection<EventInviteEntity> EventInviteEntity => _eventInviteEntity.Value;
    public IMongoCollection<EventLogEntity> EventLogEntity => _eventLogEntity.Value;
    public IMongoCollection<SystemConfigEntity> SystemConfigEntity => _systemConfigEntity.Value;
    public IMongoCollection<MobileAppConfigEntity> MobileAppConfigEntity => _mobileAppConfigEntity.Value;

    // Method to initialize lazy collections
    private void InitializeLazyCollections(DeviceDatabaseConnection deviceDatabaseSetting
    )
    {
        _deviceSessionEntity = new Lazy<IMongoCollection<DeviceSessionEntity>>(() =>
            _mongoDatabase.GetCollection<DeviceSessionEntity>(deviceDatabaseSetting.DeviceSessionCollectionName));
        _employeeMasterIdentityEntity = new Lazy<IMongoCollection<EmployeeMasterIdentityEntity>>(() =>
            _mongoDatabase.GetCollection<EmployeeMasterIdentityEntity>(deviceDatabaseSetting.EmployeeMasterCollectionName));
        _sessionLogIdentityEntity = new Lazy<IMongoCollection<SessionLogIdentityEntity>>(() =>
            _mongoDatabase.GetCollection<SessionLogIdentityEntity>(deviceDatabaseSetting.SessionLogIdentityCollectionName));
        _departmentEntity = new Lazy<IMongoCollection<DepartmentEntity>>(() =>
            _mongoDatabase.GetCollection<DepartmentEntity>(deviceDatabaseSetting.DepartmentEntityCollectionName));
        _designationEntity = new Lazy<IMongoCollection<DesignationEntity>>(() =>
            _mongoDatabase.GetCollection<DesignationEntity>(deviceDatabaseSetting.DesignationEntityCollectionName));
        _appConfigEntity = new Lazy<IMongoCollection<AppConfigEntity>>(() =>
            _mongoDatabase.GetCollection<AppConfigEntity>(deviceDatabaseSetting.AppConfigEntityCollectionName));
        _dataSyncEntity = new Lazy<IMongoCollection<DataSyncEntity>>(() =>
            _mongoDatabase.GetCollection<DataSyncEntity>(deviceDatabaseSetting.DataSyncEntityCollectionName));
        _eventEntity = new Lazy<IMongoCollection<EventEntity>>(() =>
            _mongoDatabase.GetCollection<EventEntity>(deviceDatabaseSetting.EventCollectionName));
        _eventInviteEntity = new Lazy<IMongoCollection<EventInviteEntity>>(() =>
            _mongoDatabase.GetCollection<EventInviteEntity>(deviceDatabaseSetting.EventInviteCollectionName));
        _eventLogEntity = new Lazy<IMongoCollection<EventLogEntity>>(() =>
            _mongoDatabase.GetCollection<EventLogEntity>(deviceDatabaseSetting.EventLogCollectionName));
        _systemConfigEntity = new Lazy<IMongoCollection<SystemConfigEntity>>(() =>
            _mongoDatabase.GetCollection<SystemConfigEntity>(deviceDatabaseSetting.SystemConfigCollectionName));
        _mobileAppConfigEntity = new Lazy<IMongoCollection<MobileAppConfigEntity>>(() =>
            _mongoDatabase.GetCollection<MobileAppConfigEntity>(deviceDatabaseSetting.MobileAppConfigCollectionName));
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