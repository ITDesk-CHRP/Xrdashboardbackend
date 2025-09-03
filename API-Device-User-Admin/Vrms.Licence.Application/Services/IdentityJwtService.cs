using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Vrms.Common.Dto.Registration;
using Vrms.Licence.Application.Interface;
using Vrms.Licence.Application.Models;
using Vrms.Licence.Domain.DTO_s;

namespace Vrms.Licence.Application.Services;

public class IdentityJwtService(IConfiguration config) : IIdentityJwtService
{
    public string GenerateDeviceToken(DeviceResponseDto jwtDeviceTokenResponse, IEnumerable<Claim> additionalClaims)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(config["Jwt:Key"]);

        // Add standard claims
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, jwtDeviceTokenResponse.LicenseGuid),
            new("LicenseKey", jwtDeviceTokenResponse.LicenseKey),
            new("OrganizationGuid", jwtDeviceTokenResponse.OrganizationGuid),
            new("LicenseCreateDate", jwtDeviceTokenResponse.LicenseCreateDate.ToString("o")),
            new("LicenseExpiryDate", jwtDeviceTokenResponse.LicenseExpiryDate.ToString("o")),
            new("NoOffModule", jwtDeviceTokenResponse.NoOffModule.ToString()),
            new("NoOffDevice", jwtDeviceTokenResponse.NoOffDevice.ToString()!),
            new("NoOffEmployee", jwtDeviceTokenResponse.NoOffEmployee.ToString()!),
            new("NoOffTrainer", jwtDeviceTokenResponse.NoOffTrainer.ToString()!),
            new("IsLicenseActive", jwtDeviceTokenResponse.IsLicenseActive.ToString()!),
            new("DeviceId", jwtDeviceTokenResponse.DeviceId!),
            new("DeviceType", jwtDeviceTokenResponse.DeviceType!),
            new("DeviceModalNo", jwtDeviceTokenResponse.DeviceModalNo!),
            new("DeviceSystemId", jwtDeviceTokenResponse.DeviceSystemId!),
            new("IpAddress", jwtDeviceTokenResponse.IpAddress!),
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
            new("LicenceSystemCode", loginResponseDto.LicenceSystemCode.ToString()!),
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
 