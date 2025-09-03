using Vrms.Common.Models.Common;

namespace Vrms.Customer.Domain.Models.master;

public class AutoCompleteDesignationRequest
{
    public string? DesignationName { get; set; }
}

public class TableDesignationRequest : TableRequest
{
}

public class TableDesignationResponse
{
    public string? DesignationUniqId { get; set; }
    public string? DesignationName { get; set; }
   
    public string? IsActive { get; set; }
}

public class UpdateDesignationRequest
{
    public string? DesignationUniqId { get; set; }
    public string? DesignationName { get; set; }
    public string? MasterDesignationId { get; set; }
    public int? IsActive { get; set; }
    public string? ModifiedBy { get; set; }
    public string? SessionId { get; set; }
}

public class DeleteDesignationRequest
{
    public string? DesignationUniqId { get; set; }
    public string? DeletedBy { get; set; }
    public string? SessionId { get; set; }
}