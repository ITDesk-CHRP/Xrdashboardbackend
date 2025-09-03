using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Vrms.Common.Entity.Common;

namespace Vrms.Common.Entity.Identity.Organization;

public class OrganizationMappingIdentityEntity : BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("OrganizationMappingId")]
    public string? OrganizationMappingId { get; init; }
    [BsonElement("OrganizationMappingGuid")]
    public required string? OrganizationMappingGuid { get; set; }
    [BsonElement("OrganizationGuid")] public required string? OrganizationGuid { get; set; }
    [BsonElement("LicenceGuid")] public required string? LicenceGuid { get; set; }
    [BsonElement("UserGuid")] public required string? UserGuid { get; set; }
    [BsonElement("MappingTypeCode")] public required string? MappingTypeCode { get; set; }
    [BsonElement("MappingStatusCode")] public required string? MappingStatusCode { get; set; }
    [BsonElement("MappingDate")] public required DateTime? MappingDate { get; set; }
    [BsonElement("UserRole")] public required string? UserRole { get; set; }
}