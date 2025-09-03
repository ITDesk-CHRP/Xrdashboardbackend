using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Vrms.Common.Entity.Identity.Session;

public class SessionLogIdentityEntity
{
    [BsonId] public ObjectId _id { get; set; }
    [BsonElement("SessionIdentityGuid")] public required string SessionIdentityGuid { get; set; }
    [BsonElement("LicenceGuid")] public required string LicenceGuid { get; set; }
    [BsonElement("UserGuId")] public required string UserGuId { get; set; }
    [BsonElement("TanantId")] public required string? TanantId { get; set; }

    [BsonElement("SystemUserType")] public required string? SystemUserType { get; set; }

    // [BsonElement("CompanyCode")] public required string CompanyCode { get; set; }
    // [BsonElement("LocationCode")] public required string LocationCode { get; set; }
    // [BsonElement("BranchCode")] public required string BranchCode { get; set; }
    // [BsonElement("NodeCode")] public required string NodeCode { get; set; }
    // [BsonElement("FinancialYear")] public required string FinancialYear { get; set; }
    [BsonElement("IpAddress")] public required string? IpAddress { get; set; }
    [BsonElement("Longitude")] public required string? Longitude { get; set; }
    [BsonElement("Latitude")] public required string? Latitude { get; set; }
    [BsonElement("Accuracy")] public required string? Accuracy { get; set; }
    [BsonElement("DeviceInfo")] public required string? DeviceInfo { get; set; }
    [BsonElement("LocationInfo")] public required string? LocationInfo { get; set; }
}