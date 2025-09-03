namespace Vrms.Licence.Application.Models;

public class JwtOptions
{
    public string Secret { get; set; }
    public string Expiration { get; set; }
    public bool ValidateIssuerSigningKey { get; set; }
    public bool ValidateIssuer { get; set; }
    public string Issuer { get; set; }
    public bool ValidateAudience { get; set; }
    public string Audience { get; set; }
    public bool RequireExpirationTime { get; set; }
    public bool ValidateLifetime { get; set; }
    public int RefreshTokenLifetime { get; set; }
    public string Key { get; set; }
    public int ExpirationHours { get; set; }
}

public class JwtDeviceTokenResponse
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