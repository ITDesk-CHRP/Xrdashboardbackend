using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Common.Models.Identity.License;
using Vrms.Licence.Application.Features.License.Commands;
using Vrms.Licence.Application.Interface;
using Vrms.Licence.Domain.Interface;
using Vrms.Licence.Domain.Interface.DeviceManagement;
using Vrms.Licence.Domain.Interface.Licence;
using Vrms.Licence.Domain.Models.Request;

namespace Vrms.Licence.Application.Features.DeviceManagement.Commands;

public class DeviceRequestCommands : IRequest<Result>
{
    public string? DeviceId { get; set; }
    public string? OrganizationGuid { get; set; }
    public string? LicenceKey { get; set; }
    public string? DeviceType { get; set; }
    public string? DeviceModalNo { get; set; }
    public string? DeviceSystemId { get; set; }
    public string? IpAddress { get; set; }
    public string? Latitude { get; set; }
    public string? Longitude { get; set; }
    private DateTime? CreatedOn { get; set; } = DateTime.Now;
    private DateTime? LastActivityDateTime { get; set; } = DateTime.Now;

    internal class DeviceRequestCommandsHandler(
        IDeviceManagementRepository deviceManagementRepository,
        IPasswordService passwordService,
        IMapper mapper,
        IHub sentryHub,
        IMongoIdentityDbSessionService mongoDbSessionService)
        : IRequestHandler<DeviceRequestCommands, Result>
    {
        private readonly IHub _sentryHub = sentryHub ?? throw new ArgumentNullException(nameof(sentryHub));

        public async Task<Result> Handle(DeviceRequestCommands request,
            CancellationToken cancellationToken)
        {
            if (request == null)
                return new Result<string>("INVALID_REQUEST", "ERROR",
                    [new ResponseDetails { Code = "INVALID_REQUEST", Message = "Request cannot be null" }]);

            var session = await mongoDbSessionService.StartDatabaseSession(cancellationToken);
            var childSpan = _sentryHub.GetSpan()?.StartChild("CREATE_CONTACT_CATEGORY");

            try
            {
                DeviceManagementRequest deviceManagementRequest = new DeviceManagementRequest
                {
                  DeviceId = request.DeviceId,
                    OrganizationGuid = request.OrganizationGuid,
                    LicenceKey = request.LicenceKey,
                    DeviceType = request.DeviceType,
                    DeviceModalNo = request.DeviceModalNo,
                    DeviceSystemId = request.DeviceSystemId,
                    IpAddress = request.IpAddress,
                    Latitude = request.Latitude,
                    Longitude = request.Longitude,
                };
            
                var result =
                    await deviceManagementRepository.DeviceActivation(deviceManagementRequest, session,
                        cancellationToken);
                if (result == null) await session.AbortTransactionAsync(cancellationToken);
                await session.CommitTransactionAsync(cancellationToken);
                return result;
            }
            catch (Exception ex)
            {
                await session.AbortTransactionAsync(cancellationToken);
                childSpan?.Finish(ex);
                return new Result(ErrorTypeConstant.VALIDATION_ERROR, "High",
                    [new ResponseDetails { Code = "EXCEPTION_ERROR", Message = ex.Message }]);
            }
        }
    }
}