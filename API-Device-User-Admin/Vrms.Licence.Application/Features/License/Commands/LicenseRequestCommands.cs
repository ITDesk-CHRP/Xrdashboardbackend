using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Common.Models.Identity.License;
using Vrms.Licence.Application.Interface;
using Vrms.Licence.Domain.Interface;
using Vrms.Licence.Domain.Interface.Licence;

namespace Vrms.Licence.Application.Features.License.Commands;

public class LicenseRequestCommands : IRequest<Result>
{
    public string? OrganizationGuid { get; set; }
    public string? CompanyDomain { get; set; }
    public DateTime? LicenseCreateDate { get; set; }
    public DateTime? LicenseExpiryDate { get; set; }
    public int NoOffModule { get; set; } = 0;
    public int NoOffDevice { get; set; } = 0;
    public int NoOffEmployee { get; set; } = 0;
    public string? PoNumber { get; set; }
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
              //  var licenceRequest = mapper.Map<LicenceIdentityGenrateRequest>(request);
              LicenceIdentityGenrateRequest licenceRequest = new LicenceIdentityGenrateRequest()
              {
                  OrganizationGuid = request.OrganizationGuid,
                  NoOffModule = request.NoOffModule,
                  NoOffDevice = request.NoOffDevice,
                  NoOffEmployee = request.NoOffEmployee,
                  CompanyDomain=request.CompanyDomain,
                  LicenseCreateDate=request.LicenseCreateDate,
                  LicenseExpiryDate=request.LicenseExpiryDate,
                  PoNumber = request.PoNumber
              };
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