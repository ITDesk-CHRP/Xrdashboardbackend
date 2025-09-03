using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using Vrms.Common.Dto.Registration;
using Vrms.Common.Entity.Identity.License;
using Vrms.Customer.Domain.Interface;

namespace Vrms.Customer.Infrastructure.Persistence.Repositories;

public class TenantDatabaseService : ITenantDataService
{
    private readonly string? _apiKey;
    private readonly string? _companyId;
    private readonly string? _connectionStrings;
    private readonly IMongoDatabase _identityDatabase;
    private readonly string? _licenseKey;
    private readonly string? _sessionId;
    private readonly string? _companyDomain;
    private readonly string? _workMode;
    private string _databaseLive;

    public TenantDatabaseService(IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
    {
        // Extract headers safely
        _sessionId = httpContextAccessor.HttpContext?.Request.Headers["session_id"].ToString();
        _companyId = httpContextAccessor.HttpContext?.Request.Headers["company_id"].ToString();
        _companyDomain = httpContextAccessor.HttpContext?.Request.Headers["company_domain"].ToString();
        if (string.IsNullOrEmpty(_companyDomain))
        {
            if (string.IsNullOrEmpty(_sessionId) || string.IsNullOrEmpty(_companyId))
                throw new InvalidOperationException("SessionId or CompanyId is missing in the request headers.");
        }

        _connectionStrings = configuration.GetConnectionString("MongoConnection");
        if (string.IsNullOrEmpty(_connectionStrings))
            throw new InvalidOperationException("MongoDB connection string is missing in the configuration.");

        var client = new MongoClient(_connectionStrings);
        _identityDatabase = client.GetDatabase("VRMSMaster");
    }

    public IMongoDatabase GetDatabase(bool isLive)
    {
        var sessionData = DecodeJwt(_sessionId);
       // if (sessionData == null) throw new InvalidOperationException("Failed to decode JWT session data.");

        var licenceIdentityCollection = _identityDatabase.GetCollection<LicenceIdentityEntity>("LicenceIdentity");
        var licenceDetails = licenceIdentityCollection.Find(x =>
            x.CompanyDomain == _companyDomain).FirstOrDefault();
           

        if (licenceDetails == null)
            throw new InvalidOperationException("License details not found for the provided session and company.");

        if (licenceDetails.IsLicenseActive == false)
        {
            var client = new MongoClient(_connectionStrings);
            _databaseLive = licenceDetails.DataBaseName;
            return client.GetDatabase(licenceDetails.DataBaseName);
        }
        else
        {
            var _newConnectionStrings = licenceDetails.ConnectionString;
            //   "mongodb+srv://"+licenceDetails.DatabaseUserId+":"+licenceDetails.DatabasePasswordHash+"@"+licenceDetails.DataBaseHost+".q3laozz.mongodb.net/?retryWrites=true&w=majority&appName="+licenceDetails.DataBaseHost+"";
            var client = new MongoClient(_newConnectionStrings);
            _databaseLive = licenceDetails.DataBaseName;
            return client.GetDatabase(licenceDetails.DataBaseName);
        }

        throw new InvalidOperationException("License is neither active nor in trial mode.");
    }

    public string? GetApiKey()
    {
        return _apiKey;
    }

    public string? GetConnectionString()
    {
        return _connectionStrings;
    }

    public string GetDatabase()
    {
        return _databaseLive;
    }

    private JsonTokenDecode DecodeJwt(string token)
    {
        try
        {
            if (!string.IsNullOrEmpty(token))
            {
                var parts = token.Split('.');
                if (parts.Length != 3) throw new InvalidOperationException("Invalid JWT token format.");

                var payloadJson = Base64UrlDecode(parts[1]);
                return JsonSerializer.Deserialize<JsonTokenDecode>(payloadJson);
            }
            else
            {
                return null;
            }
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