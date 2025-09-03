using MongoDB.Driver;
using Vrms.Common.Entity.Master;
using Vrms.Common.Error.Result;
using Vrms.Customer.Domain.Models.master;

namespace Vrms.Customer.Domain.Interface.master;

public interface IDepartmentRepository
{
    Task<Result> CreateAsync(DepartmentEntity departmentEntityRequest, IClientSessionHandle session,
        CancellationToken cancellationToken);
    Task<Result> UploadAsync(DepartmentEntity departmentEntityRequest, IClientSessionHandle session,
        CancellationToken cancellationToken);

    Task<Result> Autocomplete(AutoCompleteDepartmentRequest autoCompleteDepartmentRequest,
        CancellationToken cancellationToken);

    Task<Result> TableDetail(TableDepartmentRequest tableDepartmentRequest,
        CancellationToken cancellationToken);

    Task<Result> UpdateAsync(UpdateDepartmentRequest updateDepartmentRequest,
        IClientSessionHandle session,
        CancellationToken cancellationToken);

    Task<Result> DeleteAsync(DeleteDepartmentRequest deleteDepartmentRequest,
        IClientSessionHandle session,
        CancellationToken cancellationToken);
}