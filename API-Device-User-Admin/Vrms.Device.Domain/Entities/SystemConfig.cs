using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Vrms.Device.Domain.Entities;

public class SystemConfigEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("PrefixId")]
    public string? PrefixId { get; set; }
    [BsonElement("PrefixCode")]
    public string? PrefixCode { get; set; }
    [BsonElement("PrefixVal")]
    public int? PrefixVal { get; set; }
    [BsonElement("SystemDesignationCode")]
    public string? SystemDesignationCode { get; set; }
}