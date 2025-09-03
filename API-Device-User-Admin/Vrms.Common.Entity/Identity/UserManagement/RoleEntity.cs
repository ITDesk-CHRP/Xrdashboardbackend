using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Vrms.Common.Entity.Identity.UserManagement;

public class RoleIdentityEntity
{
    [BsonId] public ObjectId RolId { get; set; }

    [BsonElement("RolName")] public required string RolName { get; set; }
}