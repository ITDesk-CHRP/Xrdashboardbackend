using System.Security.Cryptography;
using MongoDB.Driver;
using Vrms.Common.Entity.Identity.License;
using Vrms.Common.Entity.Identity.Organization;
using Vrms.Common.Error.Result;
using Vrms.Common.Models.Identity.License;
using Vrms.Licence.Domain.DTO_s;
using Vrms.Licence.Domain.Interface;
using Vrms.Licence.Domain.Interface.Licence;
using Vrms.Licence.Domain.Models.Request;
using Vrms.Licence.Infrastructure.Persistence.Repositories.SelfOrganization;

namespace Vrms.Licence.Infrastructure.Persistence.Repositories.Licence;

public class LicenceIdentityRepository(IIdentityDbContext context) : ILicenceIdentityRepository
{
    public async Task<Result> CreateLicence(LicenceIdentityGenrateRequest request,
        IClientSessionHandle session,
        CancellationToken cancellationToken)
    {
        try
        {
            var userFilter = Builders<LicenceIdentityEntity>.Filter.Eq(x => x.CompanyDomain, request.CompanyDomain);
            if (await context.LicenceIdentityEntity.Find(userFilter).AnyAsync(cancellationToken))
            {
                return new Result(ErrorTypeConstant.VALIDATION_ERROR, "High",
                    [new ResponseDetails { Code = "VALIDATION_ERROR", Message = "CompanyDomain Already Exist." }]);
            }
            var checkExistingLicence = await context.LicenceIdentityEntity
                .Find(x => x.LicenseGuid == request.LicenseGuid && x.OrganizationGuid == request.OrganizationGuid)
                .SingleOrDefaultAsync(cancellationToken);
            if (checkExistingLicence == null)
            {
                // Prefix for the customer ID
                var prefix = GenerateSecureRandomAlpha(6);
                // Current date in YYYYMMDD format
                var datePart = DateTime.Now.ToString("yyyyMMdd");
                // Generate a random 8-character alphanumeric string
                var randomAlphaNumeric = GenerateSecureRandomAlphaNumeric(8);
                var licenseKey = datePart + randomAlphaNumeric;
                var dataBaseName = prefix + datePart + randomAlphaNumeric;
                string licenseGuid = Guid.NewGuid().ToString();
                var licenceIdentityEntity = new LicenceIdentityEntity
                {
                    // LicenseKey = licenseKey,
                     LicenseGuid = licenseGuid,
                    // UserGuid = request.UserGuid,
                    CompanyDomain = request.CompanyDomain,
                    DatabasePasswordSalt = licenseKey,
                    OrganizationGuid = request.OrganizationGuid,
                    LicenseCreateDate = DateTime.Now,
                    LicenseExpiryDate = DateTime.Now.AddDays(360),
                    IsTrialActive = request.IsTrialActive,
                    NoOffDevice = request.NoOffDevice,
                    NoOffEmployee = request.NoOffEmployee,
                    NoOffModule = request.NoOffModule,
                    LicenseKey = licenseKey,
                    PoNumber = request.PoNumber,
                };
                await context.LicenceIdentityEntity.InsertOneAsync(licenceIdentityEntity,
                    cancellationToken: cancellationToken);
                // var productPrefix = GenerateSecureRandomAlpha(6);
                // // Current date in YYYYMMDD format
                // var productDatePart = DateTime.Now.ToString("yyyyMMdd");
                // // Generate a random 8-character alphanumeric string
                // var productRandomAlphaNumeric = GenerateSecureRandomAlphaNumeric(8);
                // var productLicenseKey = productPrefix + productDatePart + productRandomAlphaNumeric;
                // var subscribeIdentityProductDetail = new SubscribeIdentityProductDetailEntity
                // {
                //     ProductGuid = request.ProductGuid,
                //     OrganizationGuid = request.OrganizationGuid,
                //     IsTrialActive = true,
                //     LicenseGuid = request.LicenceGuid,
                //     UserGuid = request.UserGuid,
                //     LicenseKey = licenseKey,
                //     ProductLicenseKey = productLicenseKey,
                //     LicenseCreateDate = DateTime.Now,
                //     LicenseExpiaryDate = DateTime.Now.AddDays(15),
                //     IsLicenseActive = false,
                //     ProductApiKeySalt = null,
                //     ProductApiKeyHash = null
                // };
                // await context.SubscribeIdentityProductDetailEntity.InsertOneAsync(subscribeIdentityProductDetail,
                //     cancellationToken: cancellationToken);
                // var obg = new SelfOrganizationRepository(context);
                //obg.CreateAsync(request.LicenceGuid);
            }

            var sucessDtoIdentityLicence = new SucessDtoIdentityLicence
            {
                LicenceStausCode = "LICENCE_GENERATED",
                //LicenceGuid = request.LicenseGuid,
                OrganizationGuid = request.OrganizationGuid
            };
            return new Result<SucessDtoIdentityLicence>(sucessDtoIdentityLicence, null, "SUCCESS");
        }
        catch (Exception ex)
        {
            return new Result(ErrorTypeConstant.VALIDATION_ERROR, "High",
                new List<ResponseDetails> { new() { Code = "EXCEPTION_ERROR", Message = ex.Message } });
        }
    }
    
     public async Task<Result> TableDetail(TableLicenceRequest request, CancellationToken cancellationToken)
    {
        try
        {
           
            var licenceTask = context.LicenceIdentityEntity
                .Find(_=>true)
                .Project(Builders<LicenceIdentityEntity>.Projection.Expression(c => new LicenceIdentityEntity
                {
                    OrganizationGuid = c.OrganizationGuid,
                    LicenseKey = c.LicenseKey,
                    LicenseGuid = c.LicenseGuid,
                    NoOffDevice = c.NoOffDevice,
                    NoOffEmployee = c.NoOffEmployee,
                    NoOffModule = c.NoOffModule,
                    CompanyDomain = c.CompanyDomain,
                         
                    
                }))
                .ToListAsync(cancellationToken);
            var organizationTask = context.OrganizationIdentityEntity
                .Find(_=>true)
                .Project(Builders<OrganizationIdentityEntity>.Projection.Expression(c => new OrganizationIdentityEntity
                {
                    OrganizationGuid = c.OrganizationGuid,
                    OrganizationName = c.OrganizationName,
                    LocationName = c.LocationName,
                    OrganizationSystemId = null,
                    
                }))
                .ToListAsync(cancellationToken);
            // Construct query for ContactEntity

            await Task.WhenAll( organizationTask,licenceTask);

           
            var organization = await organizationTask;
            var licence = await licenceTask;
            var query = from o in organization
                join ld in licence on o.OrganizationGuid equals ld.OrganizationGuid into ldd
                from ld in ldd.DefaultIfEmpty()
                select new TableLicenceResponse
                {
                    LicenseGuid = ld != null && ld.LicenseGuid != "" ? ld.LicenseGuid : null,
                    LicenseKey =  ld != null && ld.LicenseKey != "" ? ld.LicenseKey : null,
                    OrganizationName = o != null && o.OrganizationName != "" ? o.OrganizationName : null,
                    NoOffModule = ld?.NoOffModule,
                    NoOffDevice = ld?.NoOffDevice,
                    NoOffEmployee = ld?.NoOffEmployee,
                    LocationName = o?.LocationName,
                    CompanyDomain = ld?.CompanyDomain,
                    
                    
                };
            // Get total count before pagination
            var totalCount = query.Count();
            // Apply paging
            var pagedResult = query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();
            var finalResult = pagedResult.Select(x => new TableLicenceResponse
            {
                LicenseGuid = x.LicenseGuid,
                LicenseKey = x.LicenseKey,
                OrganizationName = x.OrganizationName,
                NoOffModule = x.NoOffModule,
                NoOffDevice = x.NoOffDevice,
                NoOffEmployee = x.NoOffEmployee,
                CompanyDomain = x.CompanyDomain,
            }).ToList();
            // Create pagination info
            var paginationInfo = new PaginationInfo
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalRecords = totalCount,
                TotalPages = (int)Math.Ceiling((double)totalCount / request.PageSize)
            };
            // Return the result with pagination info
            return new Result<List<TableLicenceResponse>>(finalResult, paginationInfo, "SUCCESS",
                "Data fetched successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

      public async Task<Result> OrganizationLicenceRequest(OrganizationLicenceRequest request,
        CancellationToken cancellationToken)
      {
          var result = context.LicenceIdentityEntity.AsQueryable()
              .Where(x => x.OrganizationGuid == request.OrganizationId).Select(x =>
                  new LicenceDetailResponseAccordingOrganization
                  {
                      LicenceGuid=x.LicenseGuid,
                      LicenceKey = x.LicenseKey,
                      LicenceExpiryDate =x.LicenseExpiryDate,
                      LicenceCreateDate = x.LicenseCreateDate,
                      NoOffDevice = x.NoOffDevice,
                      NoOffEmployee = x.NoOffEmployee,
                      NoOffTrainer = x.NoOffModule,
                      NoOffModule = x.NoOffModule,
                      CompanyDomain=x.CompanyDomain,
                  }).ToList();
       
        return new Result<List<LicenceDetailResponseAccordingOrganization>>(result, "SUCCESS", "Contact created successfully");
    }


    private static string GenerateSecureRandomAlphaNumeric(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var result = new char[length];
        var bytes = new byte[length];

        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(bytes);
        }

        for (var i = 0; i < length; i++) result[i] = chars[bytes[i] % chars.Length];

        return new string(result);
    }

    private static string GenerateSecureRandomAlpha(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        var result = new char[length];
        var bytes = new byte[length];

        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(bytes);
        }

        for (var i = 0; i < length; i++) result[i] = chars[bytes[i] % chars.Length];

        return new string(result);
    }
}