namespace Vrms.Identity.Application.Models;

public class JwtOptions
{
    public string Secret { get; set; }
    public string Expiration { get; set; }
    public bool ValidateIssuerSigningKey { get; set; }
    public bool ValidateIssuer { get; set; }
    public string Issuer { get; set; }
    public bool ValidateAudience { get; set; }
    public string Audience { get; set; }
    public bool RequireExpirationTime { get; set; }
    public bool ValidateLifetime { get; set; }
    public int RefreshTokenLifetime { get; set; }
    public string Key { get; set; }
    public int ExpirationHours { get; set; }
}