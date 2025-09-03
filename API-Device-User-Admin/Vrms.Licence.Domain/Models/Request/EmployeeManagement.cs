
using Vrms.Common.Models.Common;

namespace Vrms.Licence.Domain.Models.Request;

public class EmployeeManagementRequest
{
public string? EmailId { get; set; }
public string? MobileNumber { get; set; }
public string? UserName { get; set; }
public string? EmployeeCode { get; set; }
public string? UserLoginId { get; set; }
public string? DepartmentId { get; set; }
public string? PasswordHash { get; set; }
public string? PasswordSalt { get; set; }
public string? OrganizationGuid { get; set; }

}

// public class DeviceManagementResponse
// {
//     public string? id { get; set; }
//     public string? DeviceId { get; set; }
//     public string? DeviceGuid { get; set; }
//     public string? LicenceKey { get; set; }
//     public string? DeviceType { get; set; }
//     public string? DeviceModalNo { get; set; }
//     public DateTime? TokenCreateDate { get; set; }
//     public string? DeviceStatus { get; set; }
//     public string? Token { get; set; }
// }
// public class TableDeviceManagementRequest : TableRequest
// {
//     public string? OrganizationId { get; set; }
// }