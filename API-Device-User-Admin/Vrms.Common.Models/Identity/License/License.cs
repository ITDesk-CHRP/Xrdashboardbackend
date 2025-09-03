using Vrms.Common.Models.Common;

namespace Vrms.Common.Models.Identity.License;

public class LicenceIdentityGenrateRequest
{
    public string? LicenseKey { get; set; }
    public string? LicenseGuid { get; set; }
    public string? UserGuid { get; set; }
    public string? OrganizationGuid { get; set; }
    public string? ApiKeySalt { get; set; }
    public string? CompanyDomain { get; set; }
    public string? ApiKeyHash { get; set; }
    public DateTime? LicenseCreateDate { get; set; }
    public DateTime? LicenseExpiryDate { get; set; }
    public bool? IsTrialActive { get; set; } = false;
    public bool? IsPrimaryAccount { get; set; } = true;
    public bool? AccountType { get; set; } = false;
    public string? DataBaseName { get; set; }
    public string? DataBaseHost { get; set; }
    public string? DatabaseUserId { get; set; }
    public string? DatabasePasswordSalt { get; set; }
    public string? DatabasePasswordHash { get; set; }
    public string? ConnectionString { get; set; }
    public int NoOffModule { get; set; } = 0;
    public int NoOffDevice { get; set; } = 0;
    public int NoOffEmployee { get; set; } = 0;
    public  bool? IsLicenseActive { get; set; }
    public string? PoNumber { get; set; }
    public DateTime? CreatedOn { get; set; } = DateTime.Now;
    public DateTime? LastActivityDateTime { get; set; } = DateTime.Now;
}
public class TableLicenceRequest : TableRequest
{
}

public class TableLicenceResponse
{
    public string? LicenseKey { get; set; }
    public string? LicenseGuid { get; set; }
    public string? OrganizationName { get; set; }
    public int? NoOffModule { get; set; } = 0;
    public int? NoOffDevice { get; set; } = 0;
    public int? NoOffEmployee { get; set; } = 0;
    public string? LocationName { get; set; }
    public string? CompanyDomain { get; set; }
}