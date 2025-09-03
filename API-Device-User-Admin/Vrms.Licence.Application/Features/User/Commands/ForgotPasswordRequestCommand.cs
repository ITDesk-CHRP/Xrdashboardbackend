using AutoMapper;
using Avinyacrm.Common.Entity.Models.User;
using Avinyacrm.Common.Error.Result;
using Avinyacrm.Identity.Application.Interface;
using Avinyacrm.Identity.Domain.Interface;
using Avinyacrm.Identity.Domain.Interface.User;
using MediatR;

namespace Avinyacrm.Identity.Application.Features.User.Commands;

public class ForgotPasswordRequestCommand : IRequest<Result>
{
    public string? EmailId { get; init; }
    public string? MobileNumber { get; init; }
    public string? Password { get; init; }
    public string? IpAddress { get; init; }
    public string? Longitude { get; init; }
    public string? Latitude { get; init; }
    public string? Accuracy { get; set; }
    public string? DeviceInfo { get; init; }
    public string? LocationInfo { get; init; }
    public string? VerificationCode { get; set; }

    internal class ForgotPasswordRequestCommandHandler(
        IRegistrationRepository registrationRepository,
        IPasswordService passwordService,
        IMapper mapper,
        IHub sentryHub,
        IMongoIdentityDbSessionService mongoDbSessionService)
        : IRequestHandler<ForgotPasswordRequestCommand, Result>
    {
        private readonly IHub _sentryHub = sentryHub ?? throw new ArgumentNullException(nameof(sentryHub));

        public async Task<Result> Handle(ForgotPasswordRequestCommand request,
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
                var forgetPasswordRequest = new ForgetPasswordRequest
                {
                    EmailId = request.EmailId,
                    MobileNumber = request.MobileNumber,
                    PasswordHash = passwordHash,
                    PasswordSalt = passwordSalt,
                    RequestCode = request.VerificationCode,
                    IpAddress = request.IpAddress,
                    Longitude = request.Longitude,
                    Latitude = request.Latitude,
                    Accuracy = request.Accuracy,
                    DeviceInfo = request.DeviceInfo,
                    LocationInfo = request.LocationInfo
                };
                var result =
                    await registrationRepository.ForgetPassword(forgetPasswordRequest, session, cancellationToken);
                if (result == null) await session.AbortTransactionAsync(cancellationToken);
                await session.CommitTransactionAsync(cancellationToken);
                return result;
            }
            catch (Exception ex)
            {
                await session.AbortTransactionAsync(cancellationToken);
                childSpan?.Finish(ex);
                return new Result(ErrorTypeConstant.VALIDATION_ERROR, "High",
                    new List<ResponseDetails> { new() { Code = "EXCEPTION_ERROR", Message = ex.Message } });
            }
        }
    }
}