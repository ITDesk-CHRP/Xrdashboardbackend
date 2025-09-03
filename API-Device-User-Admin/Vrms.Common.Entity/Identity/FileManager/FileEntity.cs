using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Vrms.Common.Entity.Common;

namespace Vrms.Common.Entity.Identity.FileManager;

public class FileEntity : BaseEntity
{
    [BsonId] public ObjectId FileId { get; set; }
   
    [BsonElement("FileGuid")] public string? FileGuid { get; set; }
    [BsonElement("OrganizationGuid")] public string? OrganizationGuid { get; set; }
    [BsonElement("ProductGuid")] public string? ProductGuid { get; set; } = "";
    [BsonElement("FileName")] public string? FileName { get; set; }
    [BsonElement("ApkFileUrl")] public string? ApkFileUrl { get; set; }
    [BsonElement("ApkDeviceOutputFile")] public string? ApkDeviceOutputFile { get; set; }
    [BsonElement("PackageName")] public string? PackageName { get; set; }
    [BsonElement("ExeFileUrl")] public string? ExeFileUrl { get; set; }
    [BsonElement("ExeDeviceOutputFile")] public string? ExeDeviceOutputFile { get; set; }
    [BsonElement("ExeName")] public string? ExeName { get; set; }
    [BsonElement("FileStatus")] public string? FileStatus { get; set; } = "Active";
    [BsonElement("FileType")] public string? FileType { get; set; } = "";
    [BsonElement("FileSize")] public string? FileSize { get; set; } = "";


}