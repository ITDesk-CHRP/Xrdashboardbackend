using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Vrms.Common.Entity.Common;

namespace Vrms.Common.Entity.Identity.UserManagement;

public class UserMasterIdentityEntity : BaseEntity
{
    [BsonId] public ObjectId UserId { get; set; }

    [BsonElement("UserGuid")] public string? UserGuid { get; set; }
    [BsonElement("EmailId")] public required string EmailId { get; set; }
    [BsonElement("MobileNumber")] public required string MobileNumber { get; set; }
    [BsonElement("UserName")] public string? UserName { get; set; }
    [BsonElement("EmailIsConfirmed")] public bool? EmailIsConfirmed { get; set; } = false;
    [BsonElement("MobileNumberIsConfirmed")]
    public bool MobileNumberIsConfirmed { get; set; } = false;
    [BsonElement("AccountIsVerified")] public bool AccountIsVerified { get; set; } = false;
    [BsonElement("AccountIsActive")] public bool AccountIsActive { get; set; } = false;
    [BsonElement("AccountIsLocked")] public bool AccountIsLocked { get; set; } = false;
    [BsonElement("PasswordHash")] public required byte[] PasswordHash { get; set; }
    [BsonElement("PasswordSalt")] public required byte[] PasswordSalt { get; set; }
    [BsonElement("TenantId")] public string? TenantId { get; set; }
    [BsonElement("UserRole")] public List<RoleIdentityEntity>? UserRole { get; set; }
    [BsonElement("LicenseId")] public ObjectId LicenseId { get; set; }
    [BsonElement("LicenseGuid")] public string? LicenseGuid { get; set; }
    [BsonElement("LicenseSystemCode")] public ObjectId LicenseSystemCode { get; set; }
    [BsonElement("SystemUserType")] public string? SystemUserType { get; set; }
}