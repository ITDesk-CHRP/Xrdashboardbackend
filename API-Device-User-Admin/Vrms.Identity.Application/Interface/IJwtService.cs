using System.Security.Claims;
using Vrms.Common.Dto.Registration;

namespace Vrms.Identity.Application.Interface;

public interface IIdentityJwtService
{
    string GenerateToken(LoginResponseDto loginResponseDto, IEnumerable<Claim> additionalClaims);
}