using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Vrms.Common.Entity.Common;
using Vrms.Common.Entity.Identity.UserManagement;

namespace Vrms.Common.Entity.Customer;

public class EmployeeMasterIdentityEntity : BaseEntity
{
    [BsonId] public ObjectId EmployeeId { get; set; }

    [BsonElement("EmployeeUniqId")] public string? EmployeeUniqId { get; set; }
    [BsonElement("ManagerUniqId")] public string? ManagerGuid { get; set; }
    [BsonElement("EmployeeUniqueCode")] public required string? EmployeeUniqueCode { get; set; }
    [BsonElement("EmailId")] public required string? EmailId { get; set; }
    [BsonElement("MobileNumber")] public required string? MobileNumber { get; set; }
    [BsonElement("FirstName")] public string? FirstName { get; set; }
    [BsonElement("MiddleName")] public string? MiddleName { get; set; }
    [BsonElement("LastName")] public string? LastName { get; set; }
    [BsonElement("EmployeeCode")] public string? EmployeeCode { get; set; }
    [BsonElement("EmployeeType")] public string? EmployeeType { get; set; }
    [BsonElement("UserLoginId")] public string? UserLoginId { get; set; }
    [BsonElement("DepartmentUniqId")] public required string? DepartmentUniqId { get; set; }
    [BsonElement("CompanyUniqId")] public required string? CompanyUniqId { get; set; }
    [BsonElement("DesignationUniqId")] public required string? DesignationUniqId { get; set; }
    [BsonElement("EmailIsConfirmed")] public bool? EmailIsConfirmed { get; set; } = false;
    [BsonElement("MobileNumberIsConfirmed")]
    public bool MobileNumberIsConfirmed { get; set; } = false;
    [BsonElement("AccountIsVerified")] public bool AccountIsVerified { get; set; } = false;
    [BsonElement("AccountIsActive")] public bool AccountIsActive { get; set; } = false;
    [BsonElement("AccountIsLocked")] public bool AccountIsLocked { get; set; } = false;
    [BsonElement("PasswordHash")] public  byte[] PasswordHash { get; set; }
    [BsonElement("PasswordSalt")] public  byte[] PasswordSalt { get; set; }
    [BsonElement("TenantId")] public string? TenantId { get; set; }
    [BsonElement("UserRole")] public List<RoleIdentityEntity>? UserRole { get; set; }
    [BsonElement("LicenseGuid")] public string? LicenseGuid { get; set; }
    [BsonElement("LicenseKey")] public string? LicenseKey { get; set; }
    [BsonElement("SystemUserType")] public string? SystemUserType { get; set; }
    [BsonElement("Aadharcard")] public string? Aadharcard { get; set; }
    [BsonElement("Continent")] public string? Continent { get; set; }
    [BsonElement("Country")] public string? Country { get; set; }
    [BsonElement("State")] public string? State { get; set; }
    [BsonElement("City")] public string? City { get; set; }
    [BsonElement("PreferredLanguage")] public string? PreferredLanguage { get; set; }
}