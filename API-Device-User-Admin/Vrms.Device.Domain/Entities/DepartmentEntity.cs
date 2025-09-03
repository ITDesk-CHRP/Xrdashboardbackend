using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Vrms.Common.Entity.Common;

namespace Vrms.Device.Domain.Entities;

public class DepartmentEntity : BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("DepartmentId")]
    public string? DepartmentId { get; set; }

    [BsonElement("DepartmentUniqId")] public string? DepartmentUniqId { get; set; }
    [BsonElement("DepartmentName")] public string? DepartmentName { get; set; }

   
}