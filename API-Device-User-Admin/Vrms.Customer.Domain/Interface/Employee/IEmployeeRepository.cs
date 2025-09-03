using MongoDB.Driver;
using Vrms.Common.Entity.Customer;
using Vrms.Common.Error.Result;
using Vrms.Customer.Domain.Models.master;

namespace Vrms.Customer.Domain.Interface.Employee;

public interface IEmployeeRepository
{
    Task<Result> CreateAsync(EmployeeMasterIdentityEntity employeeMasterIdentityEntity, IClientSessionHandle session,
        CancellationToken cancellationToken);
    Task<Result> UploadAsync(EmployeeMasterIdentityEntity employeeMasterIdentityEntity,
        CancellationToken cancellationToken);

    // Task<Result> Autocomplete(AutoCompleteDepartmentRequest autoCompleteDepartmentRequest,
    //     CancellationToken cancellationToken);
    //
    Task<Result> TableDetail(TableEmployeeRequest tableEmployeeRequest,
        CancellationToken cancellationToken);
    
    Task<Result> EditDetail(EditEmployeeRequest tableEmployeeRequest,
        CancellationToken cancellationToken);
    
    Task<Result> UpdateAsync(EmployeeMasterIdentityEntity updateDepartmentRequest,
       
        CancellationToken cancellationToken);
    
    // Task<Result> DeleteAsync(DeleteDepartmentRequest deleteDepartmentRequest,
    //     IClientSessionHandle session,
    //     CancellationToken cancellationToken);
}