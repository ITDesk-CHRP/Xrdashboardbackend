using MongoDB.Driver;
using Vrms.Common.Entity.Customer;
using Vrms.Common.Entity.DataSync;
using Vrms.Common.Entity.Event;
using Vrms.Common.Entity.Identity.Session;
using Vrms.Common.Entity.Master;
using Vrms.Common.Entity.ResultDetail;
using Vrms.Common.Entity.Session;
using Vrms.Common.Entity.System;

namespace Vrms.Customer.Domain.Interface;

public interface ICustomerDbContext
{
    // Connection String for the database
    string? ConnectionStrings { get; set; }

    // MongoDB Collections for various entities
    IMongoCollection<DeviceSessionEntity> DeviceSessionEntity { get; }
    IMongoCollection<DepartmentEntity> DepartmentEntity { get; }
    IMongoCollection<DesignationEntity> DesignationEntity { get; }
    IMongoCollection<EmployeeMasterIdentityEntity> EmployeeMasterIdentityEntity { get; }
    IMongoCollection<SessionLogIdentityEntity> SessionLogIdentityEntity { get; }
    IMongoCollection<EventEntity> EventEntity { get; }
    IMongoCollection<EventInviteEntity> EventInviteEntity { get; }
    IMongoCollection<EventLogEntity> EventLogEntity { get; }
    IMongoCollection<SystemConfigEntity> SystemConfigEntity { get; }
    IMongoCollection<DataSyncEntity> DataSyncEntity { get; }
    IMongoCollection<ResultDetailEntity> ResultDetailEntity { get; }
  
}