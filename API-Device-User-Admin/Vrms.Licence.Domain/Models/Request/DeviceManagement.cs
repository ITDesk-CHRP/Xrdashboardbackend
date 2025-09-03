
using Vrms.Common.Models.Common;

namespace Vrms.Licence.Domain.Models.Request;

public class DeviceManagementRequest
{
public string? DeviceId { get; set; }
public string? DeviceGuid { get; set; }
public string? OrganizationGuid { get; set; }
public string? LicenceKey { get; set; }
public string? DeviceType { get; set; }
public string? DeviceModalNo { get; set; }
public string? DeviceSystemId { get; set; }
public string? IpAddress { get; set; }
public string? Latitude { get; set; }
public string? Longitude { get; set; }
}

public class DeviceManagementResponse
{
    public string? id { get; set; }
    public string? DeviceId { get; set; }
    public string? DeviceGuid { get; set; }
    public string? LicenceKey { get; set; }
    public string? DeviceType { get; set; }
    public string? DeviceModalNo { get; set; }
    public DateTime? TokenCreateDate { get; set; }
    public string? DeviceStatus { get; set; }
    public string? Token { get; set; }
}
public class TableDeviceManagementRequest : TableRequest
{
    public string? OrganizationId { get; set; }
}