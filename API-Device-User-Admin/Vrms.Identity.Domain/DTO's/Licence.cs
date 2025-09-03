namespace Vrms.Identity.Domain.DTO_s;

public class SuccessDtoIdentityLicence
{
    public required string LicenceStatusCode { get; set; }
    public required string LicenceGuid { get; set; }
    public required string? OrganizationGuid { get; set; }
}