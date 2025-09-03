using Vrms.Common.Models.Common;

namespace Vrms.Customer.Domain.Models.master;

public class AutoCompleteEmployeeRequest
{
    public string? EmployeeName { get; set; }
}

public class EditEmployeeRequest 
{
    public string? EmployeeGuid { get; set; }
}
public class TableEmployeeRequest : TableRequest
{
    public string? SystemUserType { get; set; }
    public string? DepartmentId { get; set; }
    public string? DesignationId { get; set; }
}

public class TableEmployeeResponse
{
    public string? EmployeeUniqId { get; set; }
    public string? EmployeeCode { get; set; }
    public string? EmployeeType { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? EmailId { get; set; }
    public string? MobileNumber { get; set; }
    public string? Department { get; set; }
    public string? DepartmentId { get; set; }
    public string? Designation { get; set; }
    public string? DesignationId { get; set; }
    public string? UserLoginId { get; set; }
    public string? LicenseGuid { get; set; }
    public string? State { get; set; }
    public string? City { get; set; }
    public string? LastActivityDateTime { get; set; }
    public string? Aadharcard { get; set; }
    public string? PreferredLanguage { get; set; }
    public string? SystemUserType { get; set; }

}

public class EmployeeRequest
{
    public string? ManagerGuid { get; set; }
    public string? EmailId { get; set; }
    public string? MobileNumber { get; set; }
    public string? UserName { get; set; }
    public string? EmployeeCode { get; set; }
    public string? EmployeeType { get; set; }
    public string? UserLoginId { get; set; }
    public string? DepartmentId { get; set; }
    public string? DesignationId { get; set; }
    public string? Password{ get; set; }
    public string? LicenseKey{ get; set; }
    public string? LicenseGuid{ get; set; }
    public string? SystemUserType{ get; set; }
}

