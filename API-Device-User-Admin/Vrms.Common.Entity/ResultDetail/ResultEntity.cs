using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Vrms.Common.Entity.Common;

namespace Vrms.Common.Entity.ResultDetail;

public class ResultDetailLog
{
    
    [BsonElement("OrgName")] 
    public string? OrgName { get; set; }
    [BsonElement("totalmodule")] 
    public int? TotalModule { get; set; }
    [BsonElement("employeeName")] 
    public string? EmployeeName { get; set; }
    [BsonElement("employeeId")] 
    public string? EmployeeId { get; set; }
    [BsonElement("moduleName")] 
    public string? ModuleName { get; set; }
    [BsonElement("retake")] 
    public int? Retake { get; set; }
    [BsonElement("lang")] 
    public string? Lang { get; set; }
    [BsonElement("guided")] 
    public string? Guided { get; set; }
    [BsonElement("complete")] 
    public bool? Complete { get; set; }
    [BsonElement("result")] 
    public string? Result { get; set; }
    public List<ResultActivityDetail>? ResultActivity { get; set; }
}

public class ResultActivityDetail
{
    [BsonElement("type")] 
    public string? Type { get; set; }
    [BsonElement("interactionType")] 
    public string? InteractionType { get; set; }
    [BsonElement("assetUsed")] 
    public string? AssetUsed { get; set; }
    [BsonElement("date")] 
    public DateTime? Date { get; set; }
    [BsonElement("time")] 
    public DateTime? Time { get; set; }
    [BsonElement("gametime")] 
    public string? GameTime { get; set; }
    [BsonElement("interscore")] 
    public int? InterScore { get; set; } = 0;
    [BsonElement("totalscore")] 
    public int? TotalScore { get; set; } = 0;

}

public class ResultDetailEntity:BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("resultId")]
    public string? ResultId { get; set; }
    [BsonElement("resultUniqId")] 
    public string? ResultUniqId { get; set; }
    [BsonElement("employeeUniqId")] 
    public string? EmployeeUniqId { get; set; }
    [BsonElement("moduleUniqId")] 
    public string? ModuleUniqId { get; set; }
    [BsonElement("score")] 
    public decimal? Score { get; set; }
    [BsonElement("passFailStatus")] 
    public string? PassFailStatus { get; set; }
    public ResultDetailLog? ResultDetailLog { get; set; }
}