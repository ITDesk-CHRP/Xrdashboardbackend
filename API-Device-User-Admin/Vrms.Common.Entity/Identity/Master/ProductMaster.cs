using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Vrms.Common.Entity.Identity.Master;

public class ProductMasterIdentityEntity
{
    [BsonId] public ObjectId ProductId { get; set; }

    [BsonElement("ProductGuid")] public required string ProductGuid { get; set; }

    [BsonElement("ProductName")] public required string ProductName { get; set; }
    [BsonElement("ProductIcon")] public required string ProductIcon { get; set; }

    [BsonElement("IsProductShowUserPanel")]
    public required bool IsProductShowOnUserPanel { get; set; }
}