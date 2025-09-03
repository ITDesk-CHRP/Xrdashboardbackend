using MongoDB.Driver;
using Vrms.Common.Entity.Contact.Address;
using Vrms.Common.Entity.Identity.DeviceManager;
using Vrms.Common.Entity.Identity.FileManager;
using Vrms.Common.Entity.Identity.License;
using Vrms.Common.Entity.Identity.Master;
using Vrms.Common.Entity.Identity.Organization;
using Vrms.Common.Entity.Identity.Session;
using Vrms.Common.Entity.Identity.UserManagement;

namespace Vrms.Licence.Domain.Interface;

public interface IIdentityDbContext
{
    // Connection String for the database
    string ConnectionStrings { get; set; }

    // MongoDB Collections for various entities
    // IMongoCollection<TenantProfileEntity> TenantProfileEntity { get; }
    IMongoCollection<RoleIdentityEntity> RoleIdentityEntity { get; }
    IMongoCollection<LicenceIdentityEntity> LicenceIdentityEntity { get; }
    IMongoCollection<UserMasterIdentityEntity> UserMasterIdentityEntity { get; }
    IMongoCollection<SessionLogIdentityEntity> SessionLogIdentityEntity { get; }
    IMongoCollection<OrganizationIdentityEntity> OrganizationIdentityEntity { get; }
    IMongoCollection<OrganizationMappingIdentityEntity> OrganizationMappingIdentityEntity { get; }
    IMongoCollection<SubscribeIdentityProductDetailEntity> SubscribeIdentityProductDetailEntity { get; }
    IMongoCollection<ProductMasterIdentityEntity> ProductMasterIdentityEntity { get; }
    IMongoCollection<PasswordChangeLogIdentityEntity> PasswordChangeLogIdentityEntity { get; }
    IMongoCollection<FileEntity> FileEntity { get; }
    IMongoCollection<FileMappingEntity> FileMappingEntity { get; }
    IMongoCollection<AddressEntity> AddressEntity { get; }
    IMongoCollection<DeviceManagerEntity> DeviceManagerEntity { get; }
}