namespace Vrms.Licence.Domain.DTO_s;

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
public class DeviceProfileDto
{
    public string primary { get; set; } = "Color.fromARGB(255, 126, 0, 194)";
    public string onPrimary { get; set; } = "Colors.white";
    public string secondary { get; set; } = "Color(0xFF00D9F5)";
    public string onSecondary { get; set; } = "Colors.white";
    public string tertiary { get; set; } = "Color.fromARGB(255, 216, 0, 144)";
    public string onTertiary { get; set; } = "Colors.white";
    public string error { get; set; } = "Color(0xFFFF4081)";
    public string onError { get; set; } = "Colors.white";
    public string background { get; set; } = "Color(0xFF101840)";
    public string onBackground { get; set; } = "Color(0xFFB0BEC5)";
    public string surface { get; set; } = "Color(0xFF1A1D2E)";
    public string onSurface { get; set; } = " Color(0xFF67BFE4)";
    public string surfaceVariant { get; set; } = "Color(0xFF20243A)";
    public string onSurfaceVariant { get; set; } = "Color(0xFF8FA8C8)";
    public string outline { get; set; } = "Color(0xFF535F76)";
    public string shadow { get; set; } = "Colors.black";
    public string inverseSurface { get; set; } = "Colors.white";
    public string onInverseSurface { get; set; } = "Color(0xFF101840)";
    public string inversePrimary { get; set; } = "Color(0xFFD4B3FF)";
    public string scrim { get; set; } = "Colors.black";
}