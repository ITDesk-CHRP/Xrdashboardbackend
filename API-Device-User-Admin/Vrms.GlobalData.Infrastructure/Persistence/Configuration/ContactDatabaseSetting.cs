namespace Avinyacrm.GlobalData.Infrastructure.Persistence.Configuration;

public class GlobalDatabaseConnection
{
    public string? ConnectionString { get; set; } = null!;
    public string DatabaseName { get; set; } = null!;
    public string PincodeCollectionName { get; set; } = null!;
    public string DocumentTypeCollectionName { get; set; } = null!;
}