using MongoDB.Driver;
using Vrms.Common.Entity.Customer;
using Vrms.Common.Error.Result;
using Vrms.Licence.Domain.Models.Request;

namespace Vrms.Licence.Domain.Interface.TrainerManagement;

public interface ITrainerManagementRepository
{
    Task<Result> Create(EmployeeMasterIdentityEntity userMasterEntity, IClientSessionHandle session,
        CancellationToken cancellationToken,string OrganizationGuid);
    // Task<Result> Table(TableDeviceManagementRequest appFileRequest,
    //     CancellationToken cancellationToken);
}