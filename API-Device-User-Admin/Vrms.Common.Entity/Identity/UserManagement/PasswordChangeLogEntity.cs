using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Vrms.Common.Entity.Identity.UserManagement;

public class PasswordChangeLogIdentityEntity
{
    [BsonId] public ObjectId _id { get; set; }
    [BsonElement("LicenceGuid")] public required string LicenceGuid { get; set; }
    [BsonElement("ActivityType")] public required string ActivityType { get; set; }
    [BsonElement("UserGuId")] public required string UserGuId { get; set; }
    [BsonElement("IpAddress")] public required string? IpAddress { get; set; }
    [BsonElement("Longitude")] public required string? Longitude { get; set; }
    [BsonElement("Latitude")] public required string? Latitude { get; set; }
    [BsonElement("Accuracy")] public required string? Accuracy { get; set; }
    [BsonElement("DeviceInfo")] public required string? DeviceInfo { get; set; }
    [BsonElement("LocationInfo")] public required string? LocationInfo { get; set; }
}