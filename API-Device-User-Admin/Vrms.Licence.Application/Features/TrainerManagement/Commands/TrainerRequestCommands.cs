using AutoMapper;
using MediatR;
using Vrms.Common.Entity.Customer;
using Vrms.Common.Error.Result;
using Vrms.Licence.Application.Interface;
using Vrms.Licence.Domain.Interface;
using Vrms.Licence.Domain.Interface.DeviceManagement;
using Vrms.Licence.Domain.Interface.TrainerManagement;
using Vrms.Licence.Domain.Models.Request;

namespace Vrms.Licence.Application.Features.TrainerManagement.Commands;

public class TrainerRequestCommands : IRequest<Result>
{
    public string? EmailId { get; set; }
    public string? MobileNumber { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Password { get; set; }
    public string? DepartmentUniqId { get; set; }
    public string? DesignationUniqId { get; set; }
    public string?UserLoginId { get; set; }
    public string? OrganizationGuid { get; set; }
    private DateTime? CreatedOn { get; set; } = DateTime.Now;
    private DateTime? LastActivityDateTime { get; set; } = DateTime.Now;

    internal class DeviceRequestCommandsHandler(
        ITrainerManagementRepository trainerManagementRepository,
        IPasswordService passwordService,
        IMapper mapper,
        IHub sentryHub,
        IMongoIdentityDbSessionService mongoDbSessionService)
        : IRequestHandler<TrainerRequestCommands, Result>
    {
        private readonly IHub _sentryHub = sentryHub ?? throw new ArgumentNullException(nameof(sentryHub));

        public async Task<Result> Handle(TrainerRequestCommands request,
            CancellationToken cancellationToken)
        {
            if (request == null)
                return new Result<string>("INVALID_REQUEST", "ERROR",
                    [new ResponseDetails { Code = "INVALID_REQUEST", Message = "Request cannot be null" }]);

            var session = await mongoDbSessionService.StartDatabaseSession(cancellationToken);
            var childSpan = _sentryHub.GetSpan()?.StartChild("CREATE_CONTACT_CATEGORY");

            try
            {
                (byte[] passwordHash, byte[] passwordSalt) = (null, null);
                (passwordHash, passwordSalt) = passwordService.HashPassword(request.Password);
                //var licenceKey = EncryptionHelper.GenerateLicenseKey("2345454534343434", "34534gdfg543vd34v34v34");
                var employeeMasterIdentityEntity = new EmployeeMasterIdentityEntity
                {
                    EmployeeUniqId = Guid.NewGuid()
                        .ToString(),
                    EmailId = request.EmailId,
                    MobileNumber = request.MobileNumber,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    PasswordHash = passwordHash,
                    PasswordSalt = passwordSalt,
                    LicenseGuid = Guid.NewGuid()
                        .ToString(),
                    UserLoginId = request.UserLoginId,
                    DepartmentUniqId = request.DepartmentUniqId,
                    DesignationUniqId = null,
                    SystemUserType = "ADMIN",
                    EmployeeUniqueCode = request.MobileNumber,
                    CompanyUniqId = null,
                };
                var result =
                    await trainerManagementRepository.Create(employeeMasterIdentityEntity, session, cancellationToken,request.OrganizationGuid);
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