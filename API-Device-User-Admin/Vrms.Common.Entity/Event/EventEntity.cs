using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Vrms.Common.Entity.Common;

namespace Vrms.Common.Entity.Event;


public class EventEntity : BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("EventId")]
    public string? EventId { get; set; }
    [BsonElement("EventUniqId")]
    public string? EventUniqId { get; set; }
    [BsonElement("EventTitle")] public string? EventTitle { get; set; }
    [BsonElement("EventDescription")] public string? EventDescription { get; set; }
    [BsonElement("EventStartDate")] public DateTime? EventStartDate { get; set; }
    [BsonElement("EventEndDate")] public DateTime? EventEndDate { get; set; }
    [BsonElement("EventLocation")] public string? EventLocation { get; set; }
    [BsonElement("DepartmentUniqId")] public string? DepartmentUniqId { get; set; }
    [BsonElement("DesignationUniqId")] public string? DesignationUniqId { get; set; }
    [BsonElement("CompanyUniqId")] public string? CompanyUniqId { get; set; }
    [BsonElement("IsOnlineMeeting")] public bool? IsOnlineMeeting { get; set; }=false;
    [BsonElement("EventAddress")] public string? EventAddress { get; set; }
    [BsonElement("EventModule")] public List<EventModule>? EventModule { get; set; }
    
   
}

public class EventModule
{
    public string? ModuleGlobalId { get; set; }
    public string? ModuleName { get; set; }
}

public class EventInviteEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("InviteDetailId")]
    public string? InviteDetailId { get; set; }
    [BsonElement("InviteUniqId")]
    public string? InviteUniqId { get; set; }
    [BsonElement("EventUniqId")]
    public string? EventUniqId { get; set; }
    [BsonElement("EmployeeUniqId")]
    public string? EmployeeUniqId { get; set; }
    [BsonElement("InviteStatus")] 
    public string? InviteStatus { get; set; }
    [BsonElement("InviteMode")] 
    public string? InviteMode { get; set; }
    [BsonElement("InviteDate")] 
    public DateTime? InviteDate { get; set; }
    [BsonElement("JoinDateTime")] 
    public DateTime? JoinDateTime { get; set; }
    [BsonElement("LeaveDateTime")] 
    public DateTime? LeaveDateTime { get; set; }
    [BsonElement("Rank")]
    public string? Rank { get; set; }
    [BsonElement("CreatedBy")] public string? CreatedBy { get; set; }
    [BsonElement("CreatedOn")] public DateTime? CreatedOn { get; set; }
    [BsonElement("LastModifiedBy")] public string? LastModifiedBy { get; set; }
    [BsonElement("LastModifiedOn")] public DateTime? LastModifiedOn { get; set; }
    [BsonElement("SessionId")] public string? SessionId { get; set; }
}

public class EventLogEntity:BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("EventLogId")]
    public string? EventLogUniqId { get; set; }
    [BsonElement("EventLogUniqId")]
    public string? EventLogId { get; set; }
    [BsonElement("EventUniqId")]
    public string? EventUniqId { get; set; }
    [BsonElement("EventStartDateTime")]
    public DateTime? EventStartDateTime { get; set; }
    [BsonElement("EventEndDateTime")]
    public DateTime? EventEndDateTime { get; set; }
    [BsonElement("TrainerId")]
    public string? TrainerUniqId { get; set; }
    [BsonElement("NooOffParticipants")]
    public int? NooOffParticipants { get; set; }
}