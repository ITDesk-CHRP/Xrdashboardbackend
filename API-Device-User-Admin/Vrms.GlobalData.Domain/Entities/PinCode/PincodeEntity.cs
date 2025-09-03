using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.Serialization.Serializers;
using Vrms.Common.Entity.Common;

namespace Vrms.GlobalData.Domain.Entities.PinCode;

public class PincodeEntity : BaseEntity
{
    // [BsonId]
    // [BsonRepresentation(BsonType.ObjectId)]
    // [BsonElement("PincodeId")]
    // public string? PincodeId { get; set; }
    [BsonId] public ObjectId Id { get; set; }

    [BsonElement("pincode")]
    [BsonSerializer(typeof(MixedTypePincodeSerializer))]
    public string Pincode { get; set; }


    [BsonElement("circlename")] public string? Circlename { get; set; }

    [BsonElement("latitude")] 
    [BsonSerializer(typeof(NullableDoubleSerializer))]
    public double? Latitude { get; set; }

    [BsonElement("longitude")] 
    [BsonSerializer(typeof(NullableDoubleSerializer))]
    public double? Longitude { get; set; }

    [BsonElement("officename")] public string? Officename { get; set; }
    [BsonElement("officetype")] public string? Officetype { get; set; }


    [BsonElement("delivery")] public string? Delivery { get; set; }

    // [BsonElement("pincode")] public string? Pincode { get; set; }
    [BsonElement("district")] public string? District { get; set; }
    [BsonElement("divisionname")] public string? Divisionname { get; set; }
    [BsonElement("regionname")] public string? Regionname { get; set; }
    [BsonElement("statename")] public string? Statename { get; set; }
}

public class MixedTypePincodeSerializer : SerializerBase<string>
{
    public override string Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
    {
        var bsonType = context.Reader.GetCurrentBsonType();
        return bsonType switch
        {
            BsonType.String => context.Reader.ReadString(),
            BsonType.Int32 => context.Reader.ReadInt32().ToString(),
            _ => throw new BsonSerializationException($"Cannot deserialize BsonType {bsonType} to string.")
        };
    }

    public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, string value)
    {
        context.Writer.WriteString(value);
    }
}
public class NullableDoubleSerializer : SerializerBase<double?>
{
    public override double? Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
    {
        var bsonType = context.Reader.GetCurrentBsonType();
        return bsonType switch
        {
            BsonType.Null => null,
            BsonType.String => double.TryParse(context.Reader.ReadString(), out var result) ? result : null,
            BsonType.Double => context.Reader.ReadDouble(),
            _ => throw new BsonSerializationException($"Cannot deserialize BsonType {bsonType} to double.")
        };
    }

    public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, double? value)
    {
        if (value.HasValue)
        {
            context.Writer.WriteDouble(value.Value);
        }
        else
        {
            context.Writer.WriteNull();
        }
    }
}