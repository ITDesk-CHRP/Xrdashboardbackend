using Vrms.Common.Error.Result;
using Vrms.Device.Domain.Models.master;

namespace Vrms.Device.Domain.Interface.DataSync;

public interface IDataSyncRepository
{
    // Task<Result> CreateAsync(EmployeeMasterIdentityEntity employeeMasterIdentityEntity, IClientSessionHandle session,
    //     CancellationToken cancellationToken);

    // Task<Result> Autocomplete(AutoCompleteDepartmentRequest autoCompleteDepartmentRequest,
    //     CancellationToken cancellationToken);
    //
    Task<Result> GetPendingData(
        CancellationToken cancellationToken);
    
    // Task<Result> UpdateAsync(UpdateDepartmentRequest updateDepartmentRequest,
    //     IClientSessionHandle session,
    //     CancellationToken cancellationToken);
    //
    // Task<Result> DeleteAsync(DeleteDepartmentRequest deleteDepartmentRequest,
    //     IClientSessionHandle session,
    //     CancellationToken cancellationToken);
}