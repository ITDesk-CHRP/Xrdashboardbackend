using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Vrms.Common.Entity.Common;

namespace Vrms.Common.Entity.Identity.DeviceManager;

public class DeviceManagerEntity : BaseEntity
{
    [BsonId] public ObjectId Id { get; set; }
    [BsonElement("DeviceId")] public string? DeviceId { get; set; }
    [BsonElement("DeviceManagerGuid")] public string? DeviceManagerGuid { get; set; }
    [BsonElement("OrganizationGuid")] public string? OrganizationGuid { get; set; }
    [BsonElement("LicenceGuid")] public string? LicenceGuid { get; set; } = "";
    [BsonElement("LicenceKey")] public string? LicenceKey { get; set; }
    [BsonElement("Token")] public string? Token { get; set; }
    [BsonElement("TokenCreateDate")] public DateTime? TokenCreateDate { get; set; }
    [BsonElement("TokenStatus")] public string? TokenStatus { get; set; }
    [BsonElement("TokenDeactivateType")] public string? TokenDeactivateType { get; set; }
    [BsonElement("DeviceType")] public string? DeviceType { get; set; }
    [BsonElement("TokenDeactivateDate")] public DateTime? TokenDeactivateDate { get; set; }


}