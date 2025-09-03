using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Vrms.Common.Entity.Session;

public class DeviceSessionEntity
{
    [BsonId] public ObjectId Id { get; set; }

    public required string CompanyCode { get; set; }
    public required string BranchCode { get; set; }
    public required string LocationCode { get; set; }
    public required string NodeCode { get; set; }
    public required string FinancialYearCode { get; set; }
    public required string DeviceId { get; set; }
    public required string SessionId { get; set; }
    public required string DeviceInfo { get; set; }
    public required string LocationInfo { get; set; }
    public bool IsActive { get; set; }
    public required string CreatedBy { get; set; }
    public string IdentitySessionId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? RevokedBy { get; set; }
    public DateTime RevokedAt { get; set; }
    public DateTime LastAccessed { get; set; }
}
