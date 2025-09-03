namespace Vrms.Common.Dto.Projection.Identity;

public class ProjectionDtoOrganizationMapping
{
    public required string MappingTypeCode { get; set; }
    public required string UserRole { get; set; }
    public required string MappingStatusCode { get; set; }
    public required string OrganizationGuid { get; set; }
}

public class ProjectionDtoOrganization
{
    public string? OrganizationLegalName { get; set; }
    public string? IndustryTypeCode { get; set; }
    public string? OrganizationType { get; set; }
    public string? OrganizationSystemType { get; set; }
    public string? OrganizationSystemId { get; set; }
    public string? OrganizationTypeCategoryCode { get; set; }
    public string? OrganizationTypeGroupCode { get; set; }
    public string? OrganizationTypeSystemCode { get; set; }
    public string? OrganizationGuid { get; set; }
}