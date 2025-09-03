namespace Vrms.Common.Dto.Dto.Identity;

public class OrganizationResponse
{
    public string? BusinessLegalName { get; set; }
    public string? IndustryTypeCode { get; set; }
    public string? EmailId { get; set; }
    public string? OrganizationType { get; set; }
    public string? OrganizationSystemType { get; set; }
    public string? OrganizationSystemId { get; set; }
    public string? OrganizationTypeCategoryCode { get; set; }
    public string? OrganizationTypeGroupCode { get; set; }
    public string? OrganizationTypeSystemCode { get; set; }
    public string? MappingTypeCode { get; set; }
    public string? UserRole { get; set; }
    public string? MappingStatusCode { get; set; }
    public string? OrganizationGuid { get; set; }
    public DateTime? LicenseCreateDate { get; set; }
    public DateTime? LicenseExpiryDate { get; set; }
    public string? LicenseKey { get; set; }
    public bool? IsTrialActive { get; set; }
    public bool? AccountType { get; set; }
    public bool? IsLicenseActive { get; set; }

    public List<ProjectionProductLicenceResponse> projectionProductLicenceResponse { get; set; }
}

public class ProjectionProductLicenceResponse
{
    public string? ProductGuid { get; set; }
    public string? ProductName { get; set; }
    public DateTime? LicenseCreateDate { get; set; }
    public DateTime? LicenseExpiryDate { get; set; }
    public string? LicenseKey { get; set; }
    public bool? IsTrialActive { get; set; }
    public string? ProductLicenceKey { get; set; }
    public bool? IsLicenseActive { get; set; }
    public string? OrganizationGuid { get; set; }
    public string? ProductIcon { get; set; }
}

public class OrganizationProfileResponse
{
    public string? OrganizationType { get; set; }
    public string? FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string? LastName { get; set; }
    public string? NameOffClientBusiness { get; set; }
    public string? BusinessLegalName { get; set; }
    public string? BusinessNameAlias { get; set; }
    public string? IndustryTypeCode { get; set; }
    public string? CityName { get; set; }
    public string? PanNo { get; set; }
    public string? GstNo { get; set; }
    public string? TanNo { get; set; }
    public string? CinNo { get; set; }
    public string? DateOfFormation { get; set; }
    public string? Address { get; set; }
}