using Vrms.Common.Entity.Identity.UserManagement;

namespace Vrms.Common.Dto.Registration;

public class Registration
{
}

public class RegistrationDto
{
    public required string UserId { get; set; }
    public required string FName { get; set; }
}

public class LoginResponseDto
{
    public required string UserId { get; set; }
    public required string EmailId { get; set; }
    public required string LicenceGuid { get; set; }
    public required object LicenceId { get; set; }
    public required object LicenceSystemCode { get; set; }
    public required string UserSystemId { get; set; }
    public required string? UserName { get; set; }
    public List<RoleIdentityEntity>? UserRole { get; set; }
    public required string? SessionId { get; set; }
    public string? TanantId { get; set; }
    public string? Token { get; set; }
    public string? SystemUserType { get; set; }
    
}

public class JsonTokenDecode
{
    public string? nameid { get; set; } = "";
    public string? TenantId { get; set; } = "";
    public string? UserId { get; set; } = "";
    public string? EmailId { get; set; } = "";
    public string? LicenseKey { get; set; } = "";
    public string? LicenceGuid { get; set; } = "";
    public string? LicenceId { get; set; } = "";
    public string? LicenceSystemCode { get; set; } = "";
    public string? UserName { get; set; } = "";
    public string? SessionId { get; set; } = "";
    public string? role { get; set; } = "";
    public string? CustomClaim { get; set; } = "";
    public int? nbf { get; set; } = 0;
    public int? exp { get; set; } = 0;
    public int? iat { get; set; } = 0;
    public string? iss { get; set; } = "";
    public string? aud { get; set; } = "";
    public string? OrganizationGuid { get; set; } = "";
}