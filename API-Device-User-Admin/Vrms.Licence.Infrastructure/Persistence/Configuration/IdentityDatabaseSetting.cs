namespace Vrms.Licence.Infrastructure.Persistence.Configuration;

public class IdentityDatabaseConnection
{
    public string ConnectionString { get; set; } = null!;
    public string DatabaseName { get; set; } = null!;
    public string TenantProfileCollectionName { get; set; } = null!;
    public string RoleIdentityCollectionName { get; set; } = null!;
    public string UserMasterIdentityCollectionName { get; set; } = null!;
    public string OrganizationIdentityCollectionName { get; set; } = null!;
    public string OrganizationMappingIdentityCollectionName { get; set; } = null!;
    public string SessionLogIdentityCollectionName { get; set; } = null!;
    public string LicenceIdentityCollectionName { get; set; } = null!;
    public string SubscribeIdentityProductDetailCollectionName { get; set; } = null!;
    public string ProductMasterIdentityCollectionName { get; set; } = null!;
    public string PasswordChangeLogIdentityCollectionName { get; set; } = null!;
    public string AddressEntityCollectionName { get; set; } = null!;
    public string FileEntityCollectionName { get; set; } = null!;
    public string FileMappingEntityCollectionName { get; set; } = null!;
    public string DeviceManagerEntityCollectionName { get; set; } = null!;
}