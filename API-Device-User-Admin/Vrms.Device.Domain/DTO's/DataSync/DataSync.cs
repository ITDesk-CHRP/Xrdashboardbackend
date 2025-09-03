namespace Vrms.Device.Domain.DTO_s.DataSync;

public class DataSyncDto
{
    public string? SyncMode { get; set; }
    public string? SyncTableName { get; set; }
    public string? SyncData { get; set; }
    public string? SyncType { get; set; }
    public string? SyncStatus { get; set; }
    public DateTime? SyncRequest { get; set; }
}