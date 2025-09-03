using Vrms.Common.Entity.ResultDetail;

namespace Vrms.Customer.Domain.Models.ResultDetail;

public class ResultDetail
{
    
}

public class ResultRequest
{
    public string? EmployeeUniqId { get; set; }
}

public class ResultDetailResponse
{
    public string? employeeUniqId { get; set; }
    public string? moduleUniqId { get; set; }
    public string? passFailStatus { get; set; }
    public decimal? score { get; set; }
    public ResultDetailLog? ResultDetailLog { get; set; }
}