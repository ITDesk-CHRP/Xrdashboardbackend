using System.Security.Claims;
using Vrms.Common.Dto.Registration;
using Vrms.Licence.Application.Models;
using Vrms.Licence.Domain.DTO_s;

namespace Vrms.Licence.Application.Interface;

public interface IIdentityJwtService
{
    string GenerateDeviceToken(DeviceResponseDto jwtDeviceTokenResponse, IEnumerable<Claim> additionalClaims);
    string GenerateToken(LoginResponseDto loginResponseDto, IEnumerable<Claim> additionalClaims);
}