using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Vrms.Common.Entity.Common;

namespace Vrms.Common.Entity.Identity.License;

public class LicenceIdentityEntity : BaseEntity
{
    [BsonId] public ObjectId LicenseId { get; set; }
   
    [BsonElement("LicenseKey")] public string? LicenseKey { get; set; }
    [BsonElement("LicenseGuid")] public string? LicenseGuid { get; set; }
    [BsonElement("UserGuid")] public string? UserGuid { get; set; }
    [BsonElement("OrganizationGuid")] public string? OrganizationGuid { get; set; }
    [BsonElement("ApiKeySalt")] public string? ApiKeySalt { get; set; }
    [BsonElement("ApiKeyHash")] public string? ApiKeyHash { get; set; }
    [BsonElement("LicenseCreateDate")] public DateTime LicenseCreateDate { get; set; }
    [BsonElement("LicenseExpiryDate")] public DateTime LicenseExpiryDate { get; set; }
    [BsonElement("IsTrialActive")] public bool? IsTrialActive { get; set; } = false;
    [BsonElement("IsPrimaryAccount")] public bool? IsPrimaryAccount { get; set; } = false;
    [BsonElement("AccountType")] public bool? AccountType { get; set; } = false;
    [BsonElement("DataBaseName")] public string? DataBaseName { get; set; }
    [BsonElement("DataBaseHost")] public string? DataBaseHost { get; set; }
    [BsonElement("DatabaseUserId")] public string? DatabaseUserId { get; set; }
    [BsonElement("DatabasePasswordSalt")] public string? DatabasePasswordSalt { get; set; }
    [BsonElement("DatabasePasswordHash")] public string? DatabasePasswordHash { get; set; }
    [BsonElement("CompanyDomain")] public string? CompanyDomain { get; set; }
    [BsonElement("ConnectionString")] public string? ConnectionString { get; set; }
    [BsonElement("NoOffModule")] public int NoOffModule { get; set; } = 0;
    [BsonElement("NoOffDevice")] public int NoOffDevice { get; set; } = 0;
    [BsonElement("NoOffEmployee")] public int NoOffEmployee { get; set; } = 0;
    [BsonElement("NoOffTrainer")] public int NoOffTrainer { get; set; } = 0;
    [BsonElement("IsLicenseActive")] public  bool IsLicenseActive { get; set; }
    [BsonElement("PoNumber")] public string? PoNumber { get; set; }
}

public class SubscribeIdentityProductDetailEntity : BaseEntity
{
    [BsonId] public ObjectId SubscriptionId { get; set; }
    [BsonElement("ProductGuid")] public required string ProductGuid { get; set; }
    [BsonElement("OrganizationGuid")] public required string OrganizationGuid { get; set; }
    [BsonElement("LicenseGuid")] public required string LicenseGuid { get; set; }
    [BsonElement("UserGuid")] public required string UserGuid { get; set; }
    [BsonElement("LicenseKey")] public required string LicenseKey { get; set; }
    [BsonElement("LicenseCreateDate")] public required DateTime LicenseCreateDate { get; set; }
    [BsonElement("LicenseExpiryDate")] public required DateTime LicenseExpiaryDate { get; set; }
    [BsonElement("IsTrialActive")] public required bool IsTrialActive { get; set; }
    [BsonElement("IsLicenseActive")] public required bool IsLicenseActive { get; set; }
    [BsonElement("ProductApiKeySalt")] public string? ProductApiKeySalt { get; set; }
    [BsonElement("ProductApiKeyHash")] public string? ProductApiKeyHash { get; set; }
    [BsonElement("ProductLicenseKey")] public string? ProductLicenseKey { get; set; }
}