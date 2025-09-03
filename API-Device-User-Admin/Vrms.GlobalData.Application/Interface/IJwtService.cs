using System.Security.Claims;

namespace Vrms.GlobalData.Application.Interface;

public interface IJwtService
{
    string GenerateToken(string userId, string tenantId, string apiKey, IEnumerable<Claim> additionalClaims);
}