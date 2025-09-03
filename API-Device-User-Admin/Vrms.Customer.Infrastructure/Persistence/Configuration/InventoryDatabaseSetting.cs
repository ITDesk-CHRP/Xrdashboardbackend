namespace Vrms.Customer.Infrastructure.Persistence.Configuration;

public class InventoryDatabaseConnection
{
    public string? ConnectionString { get; set; } = null!;
    public string DatabaseName { get; set; } = null!;
    public string DeviceSessionCollectionName { get; set; } = null!;
    public string DepartmentCollectionName { get; set; } = null!;
    public string DesignationCollectionName { get; set; } = null!;
    public string EmployeeMasterCollectionName { get; set; } = null!;
    public string SessionLogCollectionName  { get; set; } = null!;
    public string EventCollectionName  { get; set; } = null!;
    public string EventInviteCollectionName  { get; set; } = null!;
    public string EventLogCollectionName  { get; set; } = null!;
    public string SystemConfigCollectionName  { get; set; } = null!;
    public string DataSyncCollectionName  { get; set; } = null!;
    public string ResultCollectionName  { get; set; } = null!;
   
}