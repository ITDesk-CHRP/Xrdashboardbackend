using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Vrms.Common.Entity.Identity.Master;

public class FeaturesIdentityEntity
{
    [BsonId] public ObjectId FeaturesId { get; set; }

    [BsonElement("FeaturesCode")] public required string FeaturesCode { get; set; }

    [BsonElement("FeaturesName")] public required string FeaturesName { get; set; }
}