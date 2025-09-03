using MongoDB.Bson.Serialization.Attributes;

namespace Vrms.Common.Entity.Common;

public class BaseEntity
{
    [BsonElement("IsActive")] public int? IsActive { get; set; }
    [BsonElement("IsDeleted")] public int? IsDeleted { get; set; }
    [BsonElement("CreatedBy")] public string? CreatedBy { get; set; }
    [BsonElement("CreatedOn")] public DateTime? CreatedOn { get; set; }
    [BsonElement("LastModifiedBy")] public string? LastModifiedBy { get; set; }
    [BsonElement("LastModifiedOn")] public DateTime? LastModifiedOn { get; set; }
    [BsonElement("DeletedBy")] public string? DeletedBy { get; set; }
    [BsonElement("DeletedOn")] public DateTime? DeletedOn { get; set; }
    [BsonElement("SessionId")] public string? SessionId { get; set; }
   
}