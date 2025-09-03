using AutoMapper;
using Avinyacrm.Common.Error.Result;
using Avinyacrm.Common.Models.Identity.License;
using Avinyacrm.Identity.Application.Interface;
using Avinyacrm.Identity.Domain.Interface;
using Avinyacrm.Identity.Domain.Interface.Licence;
using MediatR;

namespace Avinyacrm.Identity.Application.Features.License.Commands;

public class LicenseRequestCommands : IRequest<Result>
{
    public string? LicenceGuid { get; set; }
    public string? UserGuid { get; set; }
    public string? OrganizationGuid { get; set; }
    public string? ProductGuid { get; set; }
    public string? SessionId { get; set; }
    public bool IsTrialActive { get; set; }
    private DateTime? CreatedOn { get; set; } = DateTime.Now;
    private DateTime? LastActivityDateTime { get; set; } = DateTime.Now;

    internal class LicenseRequestCommandsHandler(
        ILicenceIdentityRepository licenceIdentityRepository,
        IPasswordService passwordService,
        IMapper mapper,
        IHub sentryHub,
        IMongoIdentityDbSessionService mongoDbSessionService)
        : IRequestHandler<LicenseRequestCommands, Result>
    {
        private readonly IHub _sentryHub = sentryHub ?? throw new ArgumentNullException(nameof(sentryHub));

        public async Task<Result> Handle(LicenseRequestCommands request,
            CancellationToken cancellationToken)
        {
            if (request == null)
                return new Result<string>("INVALID_REQUEST", "ERROR",
                    [new ResponseDetails { Code = "INVALID_REQUEST", Message = "Request cannot be null" }]);

            var session = await mongoDbSessionService.StartDatabaseSession(cancellationToken);
            var childSpan = _sentryHub.GetSpan()?.StartChild("CREATE_CONTACT_CATEGORY");

            try
            {
                var licenceRequest = mapper.Map<LicenceIdentityGenrateRequest>(request);
                // var licenceRequest = new LicenceGenrateRequest
                // {
                //     LicenceGuid = request.LicenceGuid,
                //     UserGuid = request.UserGuid,
                //     OrganizationGuid = request.OrganizationGuid,
                //     ProductId = request.ProductId,
                //     IsTrialActive = request.IsTrialActive
                // };
                var result =
                    await licenceIdentityRepository.CreateLicence(licenceRequest, session,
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