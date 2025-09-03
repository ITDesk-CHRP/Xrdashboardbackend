using MongoDB.Driver;
using Vrms.Common.Error.Result;
using Vrms.Device.Domain.Models.master;

namespace Vrms.Device.Domain.Interface.System;

public interface IAppConfigRepository
{
    Task<Result> GetAppConfigAsync(
        CancellationToken cancellationToken);

    // Task<Result> Autocomplete(AutoCompleteDepartmentRequest autoCompleteDepartmentRequest,
    //     CancellationToken cancellationToken);
    //
    
    
    // Task<Result> UpdateAsync(UpdateDepartmentRequest updateDepartmentRequest,
    //     IClientSessionHandle session,
    //     CancellationToken cancellationToken);
    //
    // Task<Result> DeleteAsync(DeleteDepartmentRequest deleteDepartmentRequest,
    //     IClientSessionHandle session,
    //     CancellationToken cancellationToken);
}