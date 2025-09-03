
using Vrms.Common.Models.Common;

namespace Vrms.Licence.Domain.Models.Request;

public class OrganizationRequest
{
    public string? OrganizationId { get; set; }
    public string? OrganizationGuid { get; set; }
    public string? OrganizationSystemId { get; set; }
    public string? OfflineId { get; set; }
    public string? OrganizationCode { get; set; }
    public string? OrganizationType { get; set; }
    public string? OrganizationSystemType { get; set; }
    public string? MasterOrganizationId { get; set; }
    public string? OrganizationTypeSystemCode { get; set; }
    public string? OrganizationTypeCategoryCode { get; set; }
    public string? OrganizationAlias { get; set; }
    public string? OrganizationLegalName { get; set; }
    public string? OrganizationName { get; set; }
    public string? OrganizationTypeGroupCode { get; set; }
    public string? OrganizationBranchCode { get; set; }
    public string? SystemOrganizationTypeCode { get; set; }
    public string? SystemOrganizationCategoryCode { get; set; }
    public string? SystemOrganizationStatusCode { get; set; }
    public string? OrganizationTypeId { get; set; }
    public string? OrganizationCategoryId { get; set; }
    public string? OrganizationGroupId { get; set; }
    public string? OrganizationStatusId { get; set; }
    public string? BusinessTradeId { get; set; }
    public string? BusinessTypeId { get; set; }
    public string? IndustryId { get; set; }
    public string? PrimaryUserId { get; set; }
    public string? FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string? LastName { get; set; }
    public string? PrimaryMobileNo { get; set; }
    public string? PrimaryPhoneNo { get; set; }
    public string? OrganizationContactNo { get; set; }
    public string? PrimaryWhatsappNo { get; set; }
    public string? PrimaryLicenceGuid { get; set; }
    public string? SecondaryLicenceGuid { get; set; }
    public string? PrimaryUserGuid { get; set; }
    public string? OrganizationEmail { get; set; }
    public string? OrganizationWebsite { get; set; }
    public string? OrganizationSkype { get; set; }
    public string? LicenceNo { get; set; }
    public string? GstRegistrationType { get; set; }
    public string? TaxHead { get; set; }
    public string? GstStateCode { get; set; }
    public string? LedgerType { get; set; }
    public string? GstNo { get; set; }
    public string? PanNo { get; set; }
    public string? OrganizationSystemCode { get; set; }
    public string? Location { get; set; }
    public string? PinCode { get; set; }
    public string? OrganizationLicenceNo { get; set; }
    public string? IsIncompleteData { get; set; }
    public int? NoOffEmployee { get; set; }
    public decimal? AnnualRevenue { get; set; }
    public string? AnnualRevenueCurrencyCode { get; set; }
    public string? OrganizationStatusCode { get; set; }
    public string? TanNo { get; set; }
    public string? CinNo { get; set; }
    public string? AddressTypeCode { get; set; }
    public string? Address1 { get; set; }
    public string? Address2 { get; set; }
    public string? Address3 { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? NearestLandMark { get; set; }
    public string? Latitude { get; set; }
    public string? Longitude { get; set; }
    public string? VisitSlot { get; set; }
    public string? IsPrimaryAddress { get; set; }
    public string? SessionId { get; set; }
    public DateTime? CreatedOn { get; set; } = DateTime.Now;
    public DateTime? LastActivityDateTime { get; set; } = DateTime.Now;
    public string? SystemOrganizationGroupCode { get; set; }
    
    public int? NoOffTeamLeader { get; set; }
    public int? NoOffModule { get; set; }
    public string? LocationName { get; set; }
}
public class TableOrganizationRequest : TableRequest
{
}
public class TableChildOrganizationRequest : TableRequest
{
    public string? OrganizationId { get; set; }
}


public class TableOrganizationResponse
{
    public string? OrganizationId { get; set; }
    public string? OrganizationName { get; set; }
    public int? NoOffEmployee { get; set; }
    public string? PrimaryMobileNo { get; set; }
    public string? PrimaryEmail { get; set; }
    public string? BusinessTypeName { get; set; }
    public DateTime? LastActivityDateTime { get; set; }
    public int? NoOffActiveDevice { get; set; } = 0;
    public int? NoOffModule { get; set; } = 0;
    public string? LocationName { get; set; }
    public int? NoOffTeamLeader { get; set; } = 0;
}

public class OrganizationHeaderRequest
{
   public string? OrganizationId { get; set; }
}

public class OrganizationHeaderResponse
{
    public string? OrganizationId { get; set; }
    public string? OrganizationName { get; set; }
    public int? NoOffEmployee { get; set; }
    public string? PrimaryMobileNo { get; set; }
    public string? PrimaryEmail { get; set; }
    public string? BusinessTypeName { get; set; }
    public DateTime? LastActivityDateTime { get; set; }
    public int? NoOffActiveDevice { get; set; } = 0;
    public int? NoOffModule { get; set; } = 0;
    public string? LocationName { get; set; }
    public int? NoOffTeamLeader { get; set; } = 0;
}
public class AutoCompleteOrganizationRequest
{
    public string? SearchKey { get; set; }
}
public class AutoCompleteOrganizationResponse
{
    public string? OrganizationId { get; set; }
    public string? OrganizationName { get; set; }
    public string? Location { get; set; }
    public string? LocationName { get; set; }
    public string? GstNo { get; set; }
}