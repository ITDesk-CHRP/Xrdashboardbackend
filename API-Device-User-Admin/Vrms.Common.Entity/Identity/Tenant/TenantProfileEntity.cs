using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Vrms.Common.Entity.Common;

namespace Vrms.Common.Entity.Identity.Tenant;

public class TenantProfileIdentityEntity : BaseEntity
{
    [BsonId] public ObjectId _id { get; set; }

    [BsonElement("TenantId")] public required string TenantId { get; set; }

    [BsonElement("LicenseId")] public required string LicenseId { get; set; }

    [BsonElement("CustomerId")] public required string CustomerId { get; set; }

    [BsonElement("DomainName")] public required string DomainName { get; set; }

    [BsonElement("Theme")] public required string Theme { get; set; }

    [BsonElement("LiveDatabaseName")] public required string LiveDatabaseName { get; set; }

    [BsonElement("DemoDatabaseName")] public required string DemoDatabaseName { get; set; }
}

// public class TenantProfileEntity:BaseEntity
// {
//     [BsonId]
//     public ObjectId TenantId { get; set; }
//     [BsonElement("LicenceId")]
//     public ObjectId LicenceId { get; set; }
//     [BsonElement("CustomerId")]
//     public required string CustomerId { get; set; }
//     [BsonElement("LiveApiKeySalt")]
//     public required string LiveApiKeySalt { get; set; }
//     [BsonElement("LiveApiKeyHash")]
//     public required string LiveApiKeyHash { get; set; }
//     [BsonElement("DemoApiKeySalt")]
//     public required string DemoApiKeySalt { get; set; }
//     [BsonElement("DemoApiKeyHash")]
//     public required string DemoApiKeyHash { get; set; }
//     [BsonElement("DomainName")]
//     public required string DomainName { get; set; }
//     [BsonElement("Theme")]
//     public required string Theme { get; set; }
//     [BsonElement("CompanySystemCode")]
//     public required string CompanySystemCode { get; set; }
//     [BsonElement("LiveDatabaseName")]
//     public required string LiveDatabaseName { get; set; }
//     [BsonElement("DemoDatabaseName")]
//     public required string DemoDatabaseName { get; set; }
//     [BsonElement("LicenceNo")]
//     public required string LicenceNo { get; set; }
//     [BsonElement("LicenceCreateDate")]
//     public required DateTime LicenceCreateDate { get; set; }
//     [BsonElement("LicenceExpireDate")]
//     public required DateTime LicenceExpireDate { get; set; }
//     [BsonElement("IsTrialActive")] public required bool IsTrialActive { get; set; } = false;
//     [BsonElement("IsPrimaryAccount")] public required bool IsPrimaryAccount { get; set; } = false;
//     [BsonElement("AccountType")] public required bool AccountType { get; set; } = false;
//
// }