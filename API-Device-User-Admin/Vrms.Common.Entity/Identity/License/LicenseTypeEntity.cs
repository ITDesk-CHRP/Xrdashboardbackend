using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Vrms.Common.Entity.Identity.License;

public class LicenseTypeIdentityEntity
{
    [BsonId] public ObjectId LicenseId { get; set; }

    [BsonElement("LicenseTypeSysCode")] public required string LicenseTypeSysCode { get; set; }

    [BsonElement("LicenseType")] public required string LicenseType { get; set; }
}