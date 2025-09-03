using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Vrms.Common.Entity.Common;

namespace Vrms.Device.Domain.Entities;

public class DesignationEntity : BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("DesignationId")]
    public string? DesignationId { get; set; }
    [BsonElement("DesignationUniqId")] public string? DesignationUniqId { get; set; }
    [BsonElement("DesignationName")] public string? DesignationName { get; set; }

   
}