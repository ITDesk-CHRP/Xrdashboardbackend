using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Vrms.Common.Dto.Registration;
using Vrms.Customer.Application.Interface;

namespace Vrms.Customer.Application.Services;

public class IdentityJwtService(IConfiguration config) : IIdentityJwtService
{
    public string GenerateToken(LoginResponseDto loginResponseDto, IEnumerable<Claim> additionalClaims)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(config["Jwt:Key"]);

        // Add standard claims
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, loginResponseDto.UserSystemId),
            new("TenantId", loginResponseDto.TanantId ?? string.Empty),
            new("UserId", loginResponseDto.UserId),
            new("EmailId", loginResponseDto.EmailId),
            new("LicenceGuid", loginResponseDto.LicenceGuid),
            new("LicenceId", loginResponseDto.LicenceId.ToString()!),
            // new("LicenceSystemCode", loginResponseDto.LicenceSystemCode.ToString()!),
            new("LicenceSystemCode", ""),
            new("SystemUserType", loginResponseDto.SystemUserType!),
            new("UserName", loginResponseDto.UserName ?? string.Empty),
            new("SessionId", loginResponseDto.SessionId ?? string.Empty),
            new(ClaimTypes.Role, "Admin")
        };

        // Add additional claims if needed
        if (additionalClaims != null) claims.AddRange(additionalClaims);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddHours(1), // Token expiration time
            SigningCredentials =
                new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
            Issuer = config["Jwt:Issuer"],
            Audience = config["Jwt:Audience"]
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}

// using System.IdentityModel.Tokens.Jwt;
// using System.Security.Claims;
// using System.Text;
// using Avinyacrm.Identity.Application.DTO_s.Registration;
// using Avinyacrm.Identity.Application.Interface;
// using Avinyacrm.Identity.Application.Models;
// using Microsoft.Extensions.Options;
// using Microsoft.IdentityModel.Tokens;
//
// namespace Avinyacrm.Identity.Application.Services;
//
// public class IdentityJwtService : IIdentityJwtService
// {
//     private readonly JwtOptions _jwtSettings;
//
//     public IdentityJwtService(IOptions<JwtOptions> jwtSettings)
//     {
//         _jwtSettings = jwtSettings.Value;
//     }
//
//     public string GenerateToken(LoginResponseDto loginResponseDto, IEnumerable<Claim> additionalClaims)
//     {
//         var tokenHandler = new JwtSecurityTokenHandler();
//         if (string.IsNullOrEmpty(_jwtSettings.Key))
//             throw new ArgumentNullException(nameof(_jwtSettings.Key), "JWT Key is missing in the configuration.");
//
//         if (string.IsNullOrEmpty(_jwtSettings.Issuer))
//             throw new ArgumentNullException(nameof(_jwtSettings.Issuer), "JWT Issuer is missing in the configuration.");
//
//         if (string.IsNullOrEmpty(_jwtSettings.Audience))
//             throw new ArgumentNullException(nameof(_jwtSettings.Audience),
//                 "JWT Audience is missing in the configuration.");
//         var key = Encoding.ASCII.GetBytes(_jwtSettings.Key);
//
//         // Add standard claims
//         var claims = new List<Claim>
//         {
//             new(ClaimTypes.NameIdentifier, loginResponseDto.UserGuId),
//             new("TenantId", loginResponseDto.TanantId ?? string.Empty),
//             new("UserId", loginResponseDto.UserId.ToString()),
//             new("EmailId", loginResponseDto.EmailId),
//             new("LicenceGuid", loginResponseDto.LicenceGuid),
//             new("LicenceId", loginResponseDto.LicenceId.ToString()!),
//             new("LicenceSystemCode", loginResponseDto.LicenceSystemCode.ToString()!),
//             new("UserName", loginResponseDto.UserName ?? string.Empty),
//             new("SessionId", loginResponseDto.SessionId ?? string.Empty),
//             new(ClaimTypes.Role, "Admin")
//         };
//
//         // Add additional claims if needed
//         if (additionalClaims != null) claims.AddRange(additionalClaims);
//
//         var tokenDescriptor = new SecurityTokenDescriptor
//         {
//             Subject = new ClaimsIdentity(claims),
//             Expires = DateTime.UtcNow.AddHours(_jwtSettings.ExpirationHours), // Token expiration time
//             SigningCredentials =
//                 new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
//             Issuer = _jwtSettings.Issuer,
//             Audience = _jwtSettings.Audience
//         };
//
//         var token = tokenHandler.CreateToken(tokenDescriptor);
//         return tokenHandler.WriteToken(token);
//     }
// }