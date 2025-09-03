using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Vrms.Common.Entity.Common;

namespace Vrms.Common.Entity.Identity.Organization;

public class OrganizationIdentityEntity : BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("OrganizationId")]
    public string? OrganizationId { get; set; }
    [BsonElement("OrganizationGuid")]
    public required string OrganizationGuid { get; set; } 
    [BsonElement("OrganizationSystemId")] public required string OrganizationSystemId { get; set; }
    [BsonElement("RecordNumber")] public int? RecordNumber { get; set; }
    [BsonElement("OfflineId")] public string? OfflineId { get; set; }
    [BsonElement("OrganizationCode")] public string? OrganizationCode { get; set; }
    [BsonElement("OrganizationType")] public string? OrganizationType { get; set; }
    [BsonElement("OrganizationSystemType")] public string? OrganizationSystemType { get; set; }
   
    [BsonElement("MasterOrganizationGuid")] public string? MasterOrganizationGuid { get; set; }
    [BsonElement("OrganizationTypeSystemCode")] public  string? OrganizationTypeSystemCode { get; set; }
    [BsonElement("OrganizationTypeCategoryCode")] public  string? OrganizationTypeCategoryCode { get; set; }
    [BsonElement("OrganizationAlias")] public  string? OrganizationAlias { get; set; }
    [BsonElement("OrganizationLegalName")] public  string? OrganizationLegalName { get; set; }
    [BsonElement("OrganizationName")] public  string? OrganizationName { get; set; }
    [BsonElement("OrganizationTypeGroupCode")] public  string? OrganizationTypeGroupCode { get; set; }
    [BsonElement("OrganizationBranchCode")] public string? OrganizationBranchCode { get; set; }
    [BsonElement("SystemOrganizationTypeCode")] public string? SystemOrganizationTypeCode { get; set; }
    [BsonElement("SystemOrganizationCategoryCode")] public string? SystemOrganizationCategoryCode { get; set; }
    [BsonElement("SystemOrganizationGroupCode")] public string? SystemOrganizationGroupCode { get; set; }
    [BsonElement("SystemOrganizationStatusCode")] public string? SystemOrganizationStatusCode { get; set; }
    [BsonElement("OrganizationTypeId")] public string? OrganizationTypeId { get; set; }
    [BsonElement("OrganizationCategoryId")] public string? OrganizationCategoryId { get; set; }
    [BsonElement("OrganizationGroupId")] public string? OrganizationGroupId { get; set; }
    [BsonElement("OrganizationStatusId")] public string? OrganizationStatusId { get; set; }
    [BsonElement("BusinessTradeId")] public string? BusinessTradeId { get; set; }
    [BsonElement("BusinessTypeId")] public string? BusinessTypeId { get; set; }
    
    [BsonElement("IndustryId")] public string? IndustryId { get; set; }
    [BsonElement("PrimaryUserId")] public string? PrimaryUserId { get; set; }
    [BsonElement("FirstName")] public string? FirstName { get; set; }
    [BsonElement("MiddleName")] public string? MiddleName { get; set; }
    [BsonElement("LastName")] public string? LastName { get; set; }
    [BsonElement("PrimaryMobile")] public string? PrimaryMobileNo { get; set; }
    [BsonElement("primaryPhoneNo")] public string? PrimaryPhoneNo { get; set; }
    [BsonElement("OrganizationContactNo")] public string? OrganizationContactNo { get; set; }
    [BsonElement("PrimaryWhatsapp")] public string? PrimaryWhatsappNo { get; set; }
    [BsonElement("PrimaryLicenceGuid")] public string? PrimaryLicenceGuid { get; set; }
    [BsonElement("SecondaryLicenceGuid")] public string? SecondaryLicenceGuid { get; set; }
    [BsonElement("PrimaryUserGuid")] public string? PrimaryUserGuid { get; set; }
    [BsonElement("OrganizationEmail")] public string? OrganizationEmail { get; set; }
    [BsonElement("OrganizationWebsite")] public string? OrganizationWebsite { get; set; }
    [BsonElement("OrganizationSkype")] public string? OrganizationSkype { get; set; }
    [BsonElement("LicenceNo")] public string? LicenceNo { get; set; }
    [BsonElement("GstRegistrationType")] public string? GstRegistrationType { get; set; }
    [BsonElement("taxHead")] public string? TaxHead { get; set; }
    [BsonElement("gstStateCode")] public string? GstStateCode { get; set; }
    [BsonElement("ledgerType")] public string? LedgerType { get; set; }
    [BsonElement("GstNo")] public string? GstNo { get; set; }
    [BsonElement("PanNo")] public string? PanNo { get; set; }
    [BsonElement("OrganizationSystemCode")] public string? OrganizationSystemCode { get; set; }
    [BsonElement("Location")] public string? Location { get; set; }
    [BsonElement("PinCode")] public string? PinCode { get; set; }
    [BsonElement("OrganizationLicenceNo")] public string? OrganizationLicenceNo { get; set; }
    [BsonElement("IsIncompleteData")] public string? IsIncompleteData { get; set; }
    [BsonElement("NoOffEmployee")] public int? NoOffEmployee { get; set; }
    [BsonElement("NoOffTeamLeader")] public int? NoOffTeamLeader { get; set; } = 0;
    [BsonElement("NoOffModule")] public int? NoOffModule { get; set; } = 0;
    [BsonElement("NoOffActiveDevice")] public int? NoOffActiveDevice { get; set; } = 0;
    [BsonElement("LocationName")] public string? LocationName { get; set; } = "HO";
    [BsonElement("AnnualRevenue")] public decimal? AnnualRevenue { get; set; }
    [BsonElement("AnnualRevenueCurrencyCode")] public string? AnnualRevenueCurrencyCode { get; set; }
    [BsonElement("OrganizationStatusCode")] public string? OrganizationStatusCode { get; set; }
    [BsonElement("TanNo")] public string? TanNo { get; set; } 
    [BsonElement("CinNo")] public string? CinNo { get; set; }
    
}