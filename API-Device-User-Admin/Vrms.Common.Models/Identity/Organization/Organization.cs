namespace Vrms.Common.Models.Identity.Organization;

public class OrganizationIdentityRequest
{
    public string? LicenceGuid { get; init; }
    public string? UserGuid { get; init; }
}

public class OrganizationProfileRequest
{
    public string? LicenceGuid { get; init; }
    public string? OrganizationGuid { get; init; }
}

public class OrganizationSubscribeProductRequest
{
    public string? ProductGuid { get; set; }
    public DateTime? LicenseCreateDate { get; set; }
    public DateTime? LicenseExpiaryDate { get; set; }
    public bool? IsTrialActive { get; set; }
    public bool? ProductLicenceKey { get; set; }
    public bool? IsLicenseActive { get; set; }
}

public class ProjectionDtoOrganizationLicenceMapping
{
    public string? LicenseGuid { get; set; }
    public DateTime? LicenseCreateDate { get; set; }
    public DateTime? LicenseExpiryDate { get; set; }
    public string? LicenseKey { get; set; }
    public bool? IsTrialActive { get; set; }
    public bool? AccountType { get; set; }
    public bool? IsLicenseActive { get; set; }
    public string? OrganizationGuid { get; set; }
}

public class ProjectionDtoProductLicenceMapping
{
    public string? ProductGuid { get; set; }
    public DateTime? LicenseCreateDate { get; set; }
    public DateTime? LicenseExpiryDate { get; set; }
    public string? LicenseKey { get; set; }
    public bool? IsTrialActive { get; set; }
    public string? ProductLicenceKey { get; set; }
    public bool? IsLicenseActive { get; set; }
    public string? OrganizationGuid { get; set; }
}

public class ProjectionDtoProductMapping
{
    public string? ProductGuid { get; set; }
    public string? ProductName { get; set; }
    public string? ProductIcon { get; set; }
}