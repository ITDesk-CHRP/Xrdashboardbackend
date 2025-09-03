using Vrms.Common.Models.Common;

namespace Vrms.Device.Domain.Models.master;

public class AutoCompleteDepartmentRequest
{
    public string? DepartmentName { get; set; }
}

public class TableDepartmentRequest : TableRequest
{
}

public class TableDepartmentResponse
{
    public string? DepartmentUniqId { get; set; }
    public string? DepartmentName { get; set; }
    // public string? MasterDepartmentId { get; set; }
    // public string? MasterDepartmentName { get; set; }
    // public string? IsActive { get; set; }
}

public class UpdateDepartmentRequest
{
    public string? DepartmentUniqId { get; set; }
    public string? DepartmentName { get; set; }
    public string? MasterDepartmentId { get; set; }
    public int? IsActive { get; set; }
    public string? ModifiedBy { get; set; }
    public string? SessionId { get; set; }
}

public class DeleteDepartmentRequest
{
    public string? DepartmentUniqId { get; set; }
    public string? DeletedBy { get; set; }
    public string? SessionId { get; set; }
}