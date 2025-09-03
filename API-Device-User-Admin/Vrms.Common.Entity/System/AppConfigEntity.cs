using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Vrms.Common.Entity.Common;

namespace Vrms.Common.Entity.System;

public class AppConfigEntity : BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("ProfileId")]
    public string? ProfileId { get; set; }
    public AppColor AppColor { get; set; }
    public string? AppLogo { get; set; }
    public string? CustomerDisplayName { get; set; }
  
}

public class AppColor
{
    [BsonElement("primary")] public string? Primary { get; set; }
    [BsonElement("onPrimary")] public string? OnPrimary { get; set; }
    [BsonElement("secondary")] public string? Secondary { get; set; }
    [BsonElement("onSecondary")] public string? OnSecondary { get; set; }
    [BsonElement("tertiary")] public string? Tertiary { get; set; }
    [BsonElement("onTertiary")] public string? OnTertiary { get; set; }
    [BsonElement("error")] public string? Error { get; set; }
    [BsonElement("onError")] public string? OnError { get; set; }
    [BsonElement("background")] public string? Background { get; set; }
    [BsonElement("onBackground")] public string? OnBackground { get; set; }
    [BsonElement("surface")] public string? Surface { get; set; }
    [BsonElement("OnSurface")] public string? OnSurface { get; set; }
    [BsonElement("surfaceVariant")] public string? SurfaceVariant { get; set; }
    [BsonElement("onSurfaceVariant")] public string? OnSurfaceVariant { get; set; }
    [BsonElement("outline")] public string? Outline { get; set; }
    [BsonElement("shadow")] public string? Shadow { get; set; }
    [BsonElement("inverseSurface")] public string? InverseSurface { get; set; }
    [BsonElement("OnInverseSurface")] public string? OnInverseSurface { get; set; }
    [BsonElement("inversePrimary")] public string? InversePrimary { get; set; }
    [BsonElement("scrim")] public string? Scrim { get; set; }
}