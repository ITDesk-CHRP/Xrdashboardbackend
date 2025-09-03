namespace Avinyacrm.Common.Entity.Common;

public interface ISystemSessionProperties
{
    string CompanyCode { get; set; }
    string LocationCode { get; set; }
    string BranchCode { get; set; }
    string NodeCode { get; set; }
    string FinancialYearCode { get; set; }
    string CreatedBy { get; set; }
    string SessionId { get; set; }
}