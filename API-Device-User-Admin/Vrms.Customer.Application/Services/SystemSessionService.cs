using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using MongoDB.Driver;
using Vrms.Common.Entity.Session;
using Vrms.Common.Models.Other;
using Vrms.Customer.Application.Interface;
using Vrms.Customer.Domain.Interface;

namespace Vrms.Customer.Application.Services;

public class SystemSessionService(
    IHttpContextAccessor httpContextAccessor,
    ICustomerDbContext context,
    ITenantDataService tenantDataService)
    : ISystemSessionService
{
    public async Task<SystemSessionDetails?> ValidateSessionAsync(string createdBy, string sessionId,
        CancellationToken cancellationToken)
    {
        context.ConnectionStrings = tenantDataService.GetConnectionString();
        var systemSessionDetails = new SystemSessionDetails();
        string? _sessionId;
        _sessionId = httpContextAccessor.HttpContext?.Request.Headers["session_id"].ToString();
        var sessionData = DecodeJwt(_sessionId);
        var systemSessionDetail = await context.DeviceSessionEntity
            .Find(x => x.IdentitySessionId == sessionData.SessionId)
            .SingleOrDefaultAsync(cancellationToken);
        if (systemSessionDetail != null)
        {
            systemSessionDetails.UserId = systemSessionDetail.CreatedBy;
            systemSessionDetails.CompanyCode = systemSessionDetail.CompanyCode;
            systemSessionDetails.BranchCode = systemSessionDetail.BranchCode;
            systemSessionDetails.LocationCode = systemSessionDetail.LocationCode;
            systemSessionDetails.NodeCode = systemSessionDetail.NodeCode;
            systemSessionDetails.FinancialYearCode = systemSessionDetail.FinancialYearCode;
            systemSessionDetails.SessionId = systemSessionDetail.SessionId;
            return await Task.FromResult(systemSessionDetails);
        }

        var sessionIds = Guid.NewGuid().ToString();
        var deviceSessionEntity = new DeviceSessionEntity
        {
            IdentitySessionId = sessionData.SessionId,
            CompanyCode = "COM-101",
            BranchCode = "BM-101",
            LocationCode = "LOC-101",
            NodeCode = "NODE-101",
            FinancialYearCode = "FY-101",
            DeviceId = null,
            SessionId = sessionIds,
            DeviceInfo = null,
            LocationInfo = null,
            CreatedBy = sessionData.UserId
        };
        await context.DeviceSessionEntity.InsertOneAsync(deviceSessionEntity, cancellationToken: cancellationToken);
        systemSessionDetail = await context.DeviceSessionEntity
            .Find(x => x.IdentitySessionId == sessionData.SessionId)
            .SingleOrDefaultAsync(cancellationToken);
        return await Task.FromResult(systemSessionDetails);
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
