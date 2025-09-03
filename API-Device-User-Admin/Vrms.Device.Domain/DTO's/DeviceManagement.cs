namespace Vrms.Device.Domain.DTO_s;

public class DeviceManagementDtoFile
{
    public required string Token { get; set; }
    public required string? LicenceGuid { get; set; }
}
public class DeviceResponseDto
{
    public string LicenseGuid { get; set; }
    public string LicenseKey { get; set; }
    public string OrganizationGuid { get; set; }
    public DateTime LicenseCreateDate { get; set; }
    public DateTime LicenseExpiryDate { get; set; }
    public int NoOffModule { get; set; } = 0;
    public int NoOffDevice { get; set; } = 0;
    public int NoOffEmployee { get; set; } = 0;
    public int NoOffTrainer { get; set; } = 0;
    public bool IsLicenseActive { get; set; }
    public string DeviceId { get; set; }
    public string DeviceType { get; set; }
    public string DeviceModalNo { get; set; }
    public string DeviceSystemId { get; set; }
    public string IpAddress { get; set; }
}