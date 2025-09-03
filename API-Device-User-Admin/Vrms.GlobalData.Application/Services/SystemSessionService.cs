using System.Text;
using System.Text.Json;
using Avinyacrm.GlobalData.Domain.Interface;
using Microsoft.AspNetCore.Http;
using Vrms.Common.Models.Other;
using Vrms.GlobalData.Application.Interface;

namespace Vrms.GlobalData.Application.Services;

public class SystemSessionService(
    IHttpContextAccessor httpContextAccessor,
    IGlobalDbContext context)
    : ISystemSessionService
{
    public async Task<SystemSessionDetails?> ValidateSessionAsync(string createdBy, string sessionId,
        CancellationToken cancellationToken)
    {
        context.ConnectionStrings = context.ConnectionStrings;
        var systemSessionDetails = new SystemSessionDetails();
        string? _sessionId;
        _sessionId = httpContextAccessor.HttpContext?.Request.Headers["session_id"].ToString();
        var sessionData = DecodeJwt(_sessionId);
        return null;
    }

    public JsonTokenDecode DecodeJwt(string token)
    {
        try
        {
            var parts = token.Split('.');
            if (parts.Length != 3) throw new InvalidOperationException("Invalid JWT token format.");

            var payloadJson = Base64UrlDecode(parts[1]);
            return JsonSerializer.Deserialize<JsonTokenDecode>(payloadJson);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error decoding JWT: {ex.Message}");
            return null;
        }
    }

    private static string Base64UrlDecode(string input)
    {
        var output = input.Replace('-', '+').Replace('_', '/');
        switch (output.Length % 4)
        {
            case 2: output += "=="; break;
            case 3: output += "="; break;
        }

        var bytes = Convert.FromBase64String(output);
        return Encoding.UTF8.GetString(bytes);
    }
}

public class JsonTokenDecode
{
    public string nameid { get; set; }
    public string TenantId { get; set; }
    public string UserId { get; set; }
    public string EmailId { get; set; }
    public string LicenceGuid { get; set; }
    public string LicenceId { get; set; }
    public string LicenceSystemCode { get; set; }
    public string UserName { get; set; }
    public string SessionId { get; set; }
    public string role { get; set; }
    public string CustomClaim { get; set; }
    public int nbf { get; set; }
    public int exp { get; set; }
    public int iat { get; set; }
    public string iss { get; set; }
    public string aud { get; set; }
}