using System.Runtime.InteropServices.JavaScript;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Vrms.Common.Entity.System;

public class MobileAppConfigEntity
{
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("ConfigId")]
        public string? ConfigId { get; set; }
        [BsonElement("ConfigName")]
        public string? ConfigName { get; set; }
        [BsonElement("ConfigType")]
        public string? ConfigType { get; set; }
        [BsonElement("ConfigDetail")]
        public string? ConfigDetail { get; set; }
       
    
}

