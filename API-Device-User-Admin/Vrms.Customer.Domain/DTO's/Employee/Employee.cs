namespace Vrms.Customer.Domain.DTO_s.Employee;

public class SuccessDtoEmployee
{
    public string? EmployeeId { get; set; }
    public string? EmployeeName { get; set; }
}

public class AutocompleteDtoEmployee
{
    public string? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
}
public class EmployeeDetailsDto
{
    public string? EmployeeUniqId { get; set; }
    public string? EmailId { get; set; }
    public string? MobileNumber { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? EmployeeType { get; set; }
    public string? UserLoginId { get; set; }
    public string? DepartmentUniqId { get; set; }
    public string? DesignationUniqId { get; set; }
    public string? Country { get; set; }
    public string? State { get; set; }
    public string? City { get; set; }
    public string? PreferredLanguage { get; set; }
    public string? SystemUserType { get; set; }
    public string? Aadharcard { get; set; }
}