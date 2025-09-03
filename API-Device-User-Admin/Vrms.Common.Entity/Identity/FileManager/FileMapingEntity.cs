using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Vrms.Common.Entity.Common;

namespace Vrms.Common.Entity.Identity.FileManager;

public class FileMappingEntity : BaseEntity
{
    [BsonId] public ObjectId _id { get; set; }
    [BsonElement("FileMappingGuid")] public string? FileMappingGuid { get; set; }
    [BsonElement("FileGuid")] public string? FileGuid { get; set; }
    [BsonElement("LicenseGuid")] public string? LicenseGuid { get; set; }
    [BsonElement("UserGuid")] public string? UserGuid { get; set; }
    [BsonElement("OrganizationGuid")] public string? OrganizationGuid { get; set; }
    [BsonElement("ProductGuid")] public string? ProductGuid { get; set; }
    [BsonElement("FileAllottedDate")] public DateTime? FileAllottedDate { get; set; }
    [BsonElement("FileAllottedBy")] public string? FileAllottedBy { get; set; }

   
}