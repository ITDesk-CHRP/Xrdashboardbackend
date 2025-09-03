using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Vrms.Device.Domain.Entities;

public class DataSyncEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("SyncLogId")]
    public string? SyncLogId { get; set; }
    [BsonElement("SyncMode")] public string? SyncMode { get; set; }
    [BsonElement("SyncTableName")] public string? SyncTableName { get; set; }
    [BsonElement("SyncData")] public string? SyncData { get; set; }
    [BsonElement("SyncType")] public string? SyncType { get; set; }
    [BsonElement("SyncStatus")] public string? SyncStatus { get; set; }
    [BsonElement("SyncRequest")] public DateTime? SyncRequest { get; set; }
    [BsonElement("SyncCompleted")] public DateTime? SyncCompleted { get; set; }
}