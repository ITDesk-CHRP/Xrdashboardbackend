using Avinyacrm.Common.Entity.Common;

namespace Vrms.Common.Helper.Helper;

public class EntityMappingHelper
{
    public static void MapSessionDetails<TEntity>(TEntity entity, SystemSessionDetails sessionDetails)
        where TEntity : ISystemSessionProperties
    {
        entity.CompanyCode = sessionDetails.CompanyCode;
        entity.LocationCode = sessionDetails.LocationCode;
        entity.BranchCode = sessionDetails.BranchCode;
        entity.NodeCode = sessionDetails.NodeCode;
        entity.FinancialYearCode = sessionDetails.FinancialYearCode;
        entity.CreatedBy = sessionDetails.UserId;
        entity.SessionId = sessionDetails.SessionId;
    }
}

