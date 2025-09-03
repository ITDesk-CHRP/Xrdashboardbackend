using MongoDB.Driver;
using Vrms.Common.Entity.Customer;
using Vrms.Common.Error.Result;
using Vrms.Device.Domain.Models.master;

namespace Vrms.Device.Domain.Interface.Employee;

public interface IEmployeeRepository
{
    Task<Result> OfflineUploadAsync(EmployeeOfflineRequest employeeOfflineRequest, IClientSessionHandle session,
        CancellationToken cancellationToken);

    // Task<Result> Autocomplete(AutoCompleteDepartmentRequest autoCompleteDepartmentRequest,
    //     CancellationToken cancellationToken);
    //
    Task<Result> TableDetail(TableEmployeeRequest tableEmployeeRequest,
        CancellationToken cancellationToken);
    
    // Task<Result> UpdateAsync(UpdateDepartmentRequest updateDepartmentRequest,
    //     IClientSessionHandle session,
    //     CancellationToken cancellationToken);
    //
    // Task<Result> DeleteAsync(DeleteDepartmentRequest deleteDepartmentRequest,
    //     IClientSessionHandle session,
    //     CancellationToken cancellationToken);
}