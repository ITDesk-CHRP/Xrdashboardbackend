namespace Vrms.Licence.Domain.DTO_s;

public class SucessDtoIdentityLicence
{
    public  string? LicenceStausCode { get; set; }
    //public required string LicenceGuid { get; set; }
    public  string? OrganizationGuid { get; set; }
}

public class LicenceDetailResponseAccordingOrganization
{
    public DateTime? LicenceCreateDate { get; set; }
    public DateTime? LicenceExpiryDate { get; set; }
    public string? LicenceGuid { get; set; }
    public string? LicenceKey { get; set; }
    public int? NoOffDevice { get; set; } = 0;
    public int? NoOffTrainer { get; set; } = 0;
    public int? NoOffEmployee { get; set; } = 0;
    public int? NoOffModule { get; set; } = 0;
    public string? CompanyDomain { get; set; }
    
}

public class OrganizationLicenceRequest 
{
    public string? OrganizationId { get; set; }
}