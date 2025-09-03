using MongoDB.Driver;
using Vrms.Common.Entity.System;
using Vrms.Common.Error.Result;
using Vrms.Device.Domain.Models.master;

namespace Vrms.Device.Domain.Interface.Config;

public interface IConfigRepository
{
    Task<Result> CreateAsync(AppConfigEntity appConfigEntity, IClientSessionHandle session,
        CancellationToken cancellationToken);

    // Task<Result> Autocomplete(AutoCompleteDepartmentRequest autoCompleteDepartmentRequest,
    //     CancellationToken cancellationToken);
    //
    // Task<Result> TableDetail(TableEmployeeRequest tableEmployeeRequest,
    //     CancellationToken cancellationToken); 
    
    // Task<Result> UpdateAsync(UpdateDepartmentRequest updateDepartmentRequest,
    //     IClientSessionHandle session,
    //     CancellationToken cancellationToken);
    //
    // Task<Result> DeleteAsync(DeleteDepartmentRequest deleteDepartmentRequest,
    //     IClientSessionHandle session,
    //     CancellationToken cancellationToken);
}