namespace Vrms.Device.Infrastructure.Persistence.Configuration;

public class DeviceDatabaseConnection
{
    public string? ConnectionString { get; set; } = null!;
    public string DatabaseName { get; set; } = null!;
    public string DeviceSessionCollectionName { get; set; } = null!;
    public string EmployeeMasterCollectionName { get; set; } = null!;
    public string SessionLogIdentityCollectionName { get; set; } = null!;
    public string DepartmentEntityCollectionName { get; set; } = null!;
    public string DesignationEntityCollectionName { get; set; } = null!;
    public string AppConfigEntityCollectionName { get; set; } = null!;
    public string DataSyncEntityCollectionName { get; set; } = null!;
    public string EventCollectionName { get; set; } = null!;
    public string EventInviteCollectionName { get; set; } = null!;
    public string EventLogCollectionName { get; set; } = null!;
    public string SystemConfigCollectionName { get; set; } = null!;
    public string MobileAppConfigCollectionName { get; set; } = null!;
}