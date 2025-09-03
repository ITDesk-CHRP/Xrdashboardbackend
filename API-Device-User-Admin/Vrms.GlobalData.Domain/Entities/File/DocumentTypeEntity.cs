using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Vrms.Common.Entity.Common;

namespace Vrms.GlobalData.Domain.Entities.File;

public class DocumentTypeEntity : BaseEntity
{
    // [BsonId]
    // [BsonRepresentation(BsonType.ObjectId)]
    // [BsonElement("PincodeId")]
    // public string? PincodeId { get; set; }
    [BsonId] public ObjectId Id { get; set; }

    [BsonElement("documentType")] public string DocumentType { get; set; }

    [BsonElement("documentIcon")] public string DocumentIcon { get; set; }
    [BsonElement("documentCode")] public string DocumentCode { get; set; }
}