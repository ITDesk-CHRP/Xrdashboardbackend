namespace Vrms.Common.Models.Response.User;

public class LoginResponse
{
    public string Token { get; set; }
    public string TenantId { get; set; }
    public string ApiKey { get; set; }
    public string UserId { get; set; }
}