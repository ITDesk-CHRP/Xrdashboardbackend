using MongoDB.Driver;
using Vrms.Common.Error.Result;
using Vrms.Licence.Domain.Models.Request;

namespace Vrms.Licence.Domain.Interface.DeviceManagement;

public interface IDeviceManagementRepository
{
    Task<Result> DeviceActivation(DeviceManagementRequest userMasterEntity, IClientSessionHandle session,
        CancellationToken cancellationToken);
    Task<Result> TableDetail(TableDeviceManagementRequest appFileRequest,
        CancellationToken cancellationToken);
}