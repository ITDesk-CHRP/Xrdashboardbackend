using System.Security.Claims;
using MongoDB.Driver;
using Vrms.Common.Dto.Registration;
using Vrms.Common.Entity.Identity.Session;
using Vrms.Common.Entity.Identity.UserManagement;
using Vrms.Common.Error.Result;
using Vrms.Common.Models.Identity.User;
using Vrms.Identity.Application.Interface;
using Vrms.Identity.Domain.Interface;
using Vrms.Identity.Domain.Interface.User;

namespace Vrms.Identity.Infrastructure.Persistence.Repositories.User;

public class RegistrationRepository(
    IIdentityDbContext context,
    IPasswordService passwordService,
    IIdentityJwtService _IdentityJwtService)
    : IRegistrationRepository
{
    public async Task<Result> CreateRegistrationAsync(UserMasterIdentityEntity userMasterEntity,
        IClientSessionHandle session,
        CancellationToken cancellationToken)
    {
        var checkExistingUser = await context.UserMasterIdentityEntity
            .Find(x => x.EmailId == userMasterEntity.EmailId ||
                       x.MobileNumber == userMasterEntity.MobileNumber)
            .SingleOrDefaultAsync(cancellationToken);
        if (checkExistingUser != null)
            return new Result(ErrorTypeConstant.VALIDATION_ERROR, "High",
            [
                new ResponseDetails { Code = "VALIDATION_ERROR", Message = ErrorTypeConstant.SESSION_EXPIRE_MESSAGE }
            ]);
        await context.UserMasterIdentityEntity.InsertOneAsync(userMasterEntity, cancellationToken: cancellationToken);
        var registrationDto = new RegistrationDto
        {
            UserId = userMasterEntity.UserGuid,
            FName = userMasterEntity.UserName
        };
        return new Result<RegistrationDto>(registrationDto, null, "SUCCESS");
    }


    public async Task<Result> LoginAsync(LoginRequest loginRequest,
        IClientSessionHandle session,
        CancellationToken cancellationToken)
    {
        try
        {
            // var checkExistingUser = await context.UserMasterIdentityEntity
            //     .Find(x => x.EmailId == loginRequest.EmailId ||
            //                x.MobileNumber == loginRequest.MobileNumber)
            //     .SingleOrDefaultAsync(cancellationToken);
            // if (checkExistingUser == null)
            //     return new Result(ErrorTypeConstant.VALIDATION_ERROR, "High",
            //     [
            //         new ResponseDetails { Code = "VALIDATION_ERROR", Message = ErrorTypeConstant.USER_ID_NOTFOUND }
            //     ]);
            var userDetails = await context.UserMasterIdentityEntity
                .Find(x => x.MobileNumber == loginRequest.UserLoginId || x.EmailId == loginRequest.UserLoginId)
                .FirstOrDefaultAsync(cancellationToken);
            if (userDetails != null)
                if (passwordService.VerifyPassword(loginRequest.Password, userDetails.PasswordHash,
                        userDetails.PasswordSalt))
                {
                    var _sessionId = Guid.NewGuid().ToString();
                    var SessionIdentityLogEntity = new SessionLogIdentityEntity
                    {
                        SessionIdentityGuid = _sessionId,
                        LicenceGuid = userDetails.LicenseGuid,
                        UserGuId = userDetails.UserGuid,
                        TanantId = userDetails.TenantId,
                        SystemUserType = userDetails.SystemUserType,
                        IpAddress = loginRequest.IpAddress,
                        Longitude = loginRequest.Longitude,
                        Latitude = loginRequest.Latitude,
                        DeviceInfo = loginRequest.DeviceInfo,
                        LocationInfo = loginRequest.LocationInfo,
                        Accuracy = loginRequest.Accuracy
                    };
                    var loginDto = new LoginResponseDto
                    {
                        UserSystemId = userDetails.UserId.ToString(),
                        EmailId = userDetails.EmailId,
                        LicenceGuid = userDetails.LicenseGuid,
                        LicenceId = userDetails.LicenseId,
                        LicenceSystemCode = userDetails.LicenseSystemCode,
                        UserName = userDetails.UserName,
                        UserId = userDetails.UserGuid,
                        UserRole = userDetails.UserRole,
                        TanantId = userDetails.TenantId,
                        SessionId = _sessionId
                    };
                    var additionalClaims = new List<Claim> { new("CustomClaim", "CustomValue") };
                    var token = _IdentityJwtService.GenerateToken(loginDto, additionalClaims);
                    await context.SessionLogIdentityEntity.InsertOneAsync(SessionIdentityLogEntity,
                        cancellationToken: cancellationToken);
                    return new Result<string>(token, null, "SUCCESS");
                }
                else
                {
                    return new Result(ErrorTypeConstant.VALIDATION_ERROR, "High",
                    [
                        new ResponseDetails { Code = "LOGIN_ERROR", Message = ErrorTypeConstant.WRONG_PASSWORD }
                    ]);
                }

            return new Result(ErrorTypeConstant.VALIDATION_ERROR, "High",
            [
                new ResponseDetails { Code = "VALIDATION_ERROR", Message = ErrorTypeConstant.SESSION_EXPIRE_MESSAGE }
            ]);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<Result> ForgetPassword(ForgetPasswordRequest request, IClientSessionHandle session,
        CancellationToken cancellationToken)
    {
        var filter = Builders<UserMasterIdentityEntity>.Filter.And(
            Builders<UserMasterIdentityEntity>.Filter.Eq(x => x.MobileNumber, request.MobileNumber),
            Builders<UserMasterIdentityEntity>.Filter.Eq(x => x.EmailId, request.EmailId)
        );
        var userStatus = await context.UserMasterIdentityEntity.Find(filter)
            .FirstOrDefaultAsync(cancellationToken);
        if (userStatus == null)
            return new Result(
                ErrorTypeConstant.VALIDATION_ERROR,
                "WARNING",
                [new ResponseDetails { Code = ErrorTypeConstant.VALIDATION_ERROR, Message = "User Not Found" }]
            );
        var update = Builders<UserMasterIdentityEntity>.Update
            .Set(x => x.PasswordHash, request.PasswordHash)
            .Set(x => x.PasswordSalt, request.PasswordSalt);
        await context.UserMasterIdentityEntity.UpdateOneAsync(session, filter, update,
            cancellationToken: cancellationToken);
        var passwordChangeLogEntity = new PasswordChangeLogIdentityEntity
        {
            LicenceGuid = userStatus.LicenseGuid,
            ActivityType = "FORGOT_PASSWORD",
            UserGuId = userStatus.UserGuid,
            IpAddress = request.IpAddress,
            Longitude = request.Longitude,
            Latitude = request.Latitude,
            Accuracy = request.Accuracy,
            DeviceInfo = request.DeviceInfo,
            LocationInfo = request.LocationInfo
        };
        await context.PasswordChangeLogIdentityEntity.InsertOneAsync(passwordChangeLogEntity,
            cancellationToken: cancellationToken);

        var groupDto = new RegistrationDto
        {
            UserId = userStatus.UserGuid,
            FName = userStatus.UserName
        };
        return new Result<RegistrationDto>(groupDto, "SUCCESS", "Category update successfully");
    }
}