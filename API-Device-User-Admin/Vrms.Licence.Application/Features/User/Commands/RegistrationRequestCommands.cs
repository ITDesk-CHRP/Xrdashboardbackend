using AutoMapper;
using Avinyacrm.Common.Entity.Identity.UserManagement;
using Avinyacrm.Common.Error.Result;
using Avinyacrm.Identity.Application.Interface;
using Avinyacrm.Identity.Domain.Interface;
using Avinyacrm.Identity.Domain.Interface.User;
using MediatR;

namespace Avinyacrm.Identity.Application.Features.User.Commands;

public class RegistrationRequestCommands : IRequest<Result>
{
    public string? MobileNo { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
    public string? ConfirmPassword { get; set; }

    internal class RegistrationRequestCommandHandler(
        IRegistrationRepository registrationRepository,
        IPasswordService passwordService,
        IMapper mapper,
        IHub sentryHub,
        IMongoIdentityDbSessionService mongoDbSessionService)
        : IRequestHandler<RegistrationRequestCommands, Result>
    {
        private readonly IHub _sentryHub = sentryHub ?? throw new ArgumentNullException(nameof(sentryHub));

        public async Task<Result> Handle(RegistrationRequestCommands request,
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
                var userMasterEntity = new UserMasterIdentityEntity
                {
                    UserGuid = Guid.NewGuid()
                        .ToString(),
                    EmailId = request.Email,
                    MobileNumber = request.MobileNo,
                    UserName = request.Email,
                    PasswordHash = passwordHash,
                    PasswordSalt = passwordSalt,
                    LicenseGuid = Guid.NewGuid()
                        .ToString()
                };
                var result =
                    await registrationRepository.CreateRegistrationAsync(userMasterEntity, session, cancellationToken);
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