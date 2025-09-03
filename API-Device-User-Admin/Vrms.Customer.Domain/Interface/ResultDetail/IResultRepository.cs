using MongoDB.Driver;
using Vrms.Common.Entity.Master;
using Vrms.Common.Entity.ResultDetail;
using Vrms.Common.Error.Result;
using Vrms.Customer.Domain.Models.ResultDetail;

namespace Vrms.Customer.Domain.Interface.ResultDetail;

public interface IResultRepository
{
    Task<Result> CreateAsync(ResultDetailEntity resultDetailEntity, IClientSessionHandle session,
        CancellationToken cancellationToken);
    Task<Result> ResultDetail(ResultRequest resultRequest,
        CancellationToken cancellationToken);

    // Task<Common.Error.Result.Result> Autocomplete(AutoCompleteDepartmentRequest autoCompleteDepartmentRequest,
    //     CancellationToken cancellationToken);
    //
    // Task<Common.Error.Result.Result> TableDetail(TableDepartmentRequest tableDepartmentRequest,
    //     CancellationToken cancellationToken);
    //
    // Task<Common.Error.Result.Result> UpdateAsync(UpdateDepartmentRequest updateDepartmentRequest,
    //     IClientSessionHandle session,
    //     CancellationToken cancellationToken);
    //
    // Task<Common.Error.Result.Result> DeleteAsync(DeleteDepartmentRequest deleteDepartmentRequest,
    //     IClientSessionHandle session,
    //     CancellationToken cancellationToken);
}