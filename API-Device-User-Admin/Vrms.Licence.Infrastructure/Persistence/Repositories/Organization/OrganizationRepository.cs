using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

using MongoDB.Driver;
using Vrms.Common.Dto.Dto.Identity;
using Vrms.Common.Dto.Projection.Identity;
using Vrms.Common.Entity.Contact.Address;
using Vrms.Common.Entity.Identity.License;
using Vrms.Common.Entity.Identity.Master;
using Vrms.Common.Entity.Identity.Organization;
using Vrms.Common.Entity.Identity.UserManagement;
using Vrms.Common.Error.Result;
using Vrms.Common.Models.Common;
using Vrms.Common.Models.Identity.Organization;
using Vrms.Licence.Application.Interface;
using Vrms.Licence.Domain.DTO_s;
using Vrms.Licence.Domain.Interface;
using Vrms.Licence.Domain.Interface.Organization;
using Vrms.Licence.Domain.Models.Request;

namespace Vrms.Licence.Infrastructure.Persistence.Repositories.Organization;

public class OrganizationIdentityRepository(IIdentityDbContext context,IPasswordService passwordService) : IOrganizationIdentityRepository
{
    public async Task<Result> CreateOrganization(OrganizationRequest request,
        IClientSessionHandle session,
        
        CancellationToken cancellationToken)
    {
        try
        {
            // Check if the user email already exists
            // var userFilter = Builders<UserMasterIdentityEntity>.Filter.Eq(x => x.EmailId, request.OrganizationEmail);
            // if (await context.UserMasterIdentityEntity.Find(userFilter).AnyAsync(cancellationToken))
            // {
            //     return new Result(ErrorTypeConstant.VALIDATION_ERROR, "High",
            //         new List<ResponseDetails> { new() { Code = "VALIDATION_ERROR", Message = "User Already Exist." } });
            // }

            // Check if the organization email already exists
            // var orgFilter = Builders<OrganizationIdentityEntity>.Filter.Eq(x => x.OrganizationEmail, request.OrganizationEmail);
            // if (await context.OrganizationIdentityEntity.Find(orgFilter).AnyAsync(cancellationToken))
            // {
            //     return new Result(ErrorTypeConstant.VALIDATION_ERROR, "High",
            //         new List<ResponseDetails> { new() { Code = "VALIDATION_ERROR", Message = ErrorTypeConstant.SESSION_EXPIRE_MESSAGE } });
            // }

            // Generate unique identifiers
            string primaryUserGuid = Guid.NewGuid().ToString();
            string organizationGuid = Guid.NewGuid().ToString();
            string organizationMappingGuid = Guid.NewGuid().ToString();

            // Hash password
            // var (passwordHash, passwordSalt) = passwordService.HashPassword(request.PrimaryMobileNo + "@123");
            // var userMasterEntity = new UserMasterIdentityEntity
            // {
            //     UserGuid = primaryUserGuid,
            //     EmailId = request.OrganizationEmail,
            //     MobileNumber = request.PrimaryMobileNo,
            //     UserName = request.OrganizationEmail,
            //     PasswordHash = passwordHash,
            //     PasswordSalt = passwordSalt,
            //     LicenseGuid = Guid.NewGuid()
            //         .ToString()
            // };
            // await context.UserMasterIdentityEntity.InsertOneAsync(session,userMasterEntity, cancellationToken: cancellationToken);
            if (request.MasterOrganizationId == "")
            {
                request.MasterOrganizationId = null;
            }
            
            OrganizationIdentityEntity organizationIdentityEntity = new OrganizationIdentityEntity
            {
                OrganizationGuid = organizationGuid,
                OrganizationSystemId = request.OrganizationSystemId,
                OfflineId = request.OfflineId,
                OrganizationCode = request.OrganizationCode,
                OrganizationType = request.OrganizationType,
                OrganizationSystemType = request.OrganizationSystemType,
                MasterOrganizationGuid = request.MasterOrganizationId,
                // OrganizationTypeSystemCode = request.OrganizationTypeSystemCode,
                // OrganizationTypeCategoryCode = request.OrganizationTypeCategoryCode,
                OrganizationAlias = request.OrganizationAlias,
                OrganizationLegalName = request.OrganizationLegalName,
                OrganizationName = request.OrganizationName,
                // OrganizationTypeGroupCode = request.OrganizationTypeGroupCode,
                OrganizationBranchCode = request.OrganizationBranchCode,
                SystemOrganizationTypeCode = request.SystemOrganizationTypeCode,
                SystemOrganizationCategoryCode = request.SystemOrganizationCategoryCode,
                SystemOrganizationGroupCode = request.SystemOrganizationGroupCode,
                SystemOrganizationStatusCode = request.SystemOrganizationStatusCode,
                OrganizationTypeId = request.OrganizationTypeId,
                OrganizationCategoryId = request.OrganizationCategoryId,
                OrganizationGroupId = request.OrganizationGroupId,
                OrganizationStatusId = request.OrganizationStatusId,
                BusinessTradeId = request.BusinessTradeId,
                BusinessTypeId = request.BusinessTypeId,
                IndustryId = request.IndustryId,
                PrimaryUserId = request.PrimaryUserId,
                FirstName = request.FirstName,
                MiddleName = request.MiddleName,
                LastName = request.LastName,
                PrimaryMobileNo = request.PrimaryMobileNo,
                PrimaryPhoneNo= request.PrimaryPhoneNo,
                OrganizationContactNo = request.OrganizationContactNo,
                PrimaryWhatsappNo = request.PrimaryWhatsappNo,
                PrimaryLicenceGuid = request.PrimaryLicenceGuid,
                SecondaryLicenceGuid = request.SecondaryLicenceGuid,
                PrimaryUserGuid = primaryUserGuid,
                OrganizationEmail = request.OrganizationEmail,
                OrganizationWebsite = request.OrganizationWebsite,
                OrganizationSkype = request.OrganizationSkype,
                LicenceNo = request.LicenceNo,
                GstRegistrationType = request.GstRegistrationType,
                TaxHead = request.TaxHead,
                GstStateCode = request.GstStateCode,
                LedgerType = request.LedgerType,
                GstNo = request.GstNo,
                PanNo = request.PanNo,
                OrganizationSystemCode = request.OrganizationSystemCode,
                Location = request.Location,
                PinCode = request.PinCode,
                OrganizationLicenceNo = request.OrganizationLicenceNo,
                IsIncompleteData = "0",
                NoOffEmployee = request.NoOffEmployee,
                AnnualRevenue = request.AnnualRevenue,
                AnnualRevenueCurrencyCode = request.AnnualRevenueCurrencyCode,
                OrganizationStatusCode = request.OrganizationStatusCode,
                TanNo = request.TanNo,
                CinNo = request.CinNo,
                LocationName = request.LocationName
            };
            await context.OrganizationIdentityEntity.InsertOneAsync(session,organizationIdentityEntity, cancellationToken: cancellationToken);
       
            var organizationIdentityMappingEntity = new OrganizationMappingIdentityEntity
            {
                OrganizationMappingGuid = organizationMappingGuid,
                OrganizationGuid = organizationGuid,
                LicenceGuid = organizationIdentityEntity.PrimaryLicenceGuid,
                UserGuid = primaryUserGuid,
                MappingTypeCode = "CUSTOMER",
                MappingStatusCode = "APPROVED",
                MappingDate = DateTime.Now,
                UserRole = "ADMIN"
            };
            await context.OrganizationMappingIdentityEntity.InsertOneAsync(session,organizationIdentityMappingEntity,
                cancellationToken: cancellationToken);
            AddressEntity addressEntity = new AddressEntity()
            {
                RowContactId = null,
                ContactBookId = null,
                ContactPersonId = primaryUserGuid,
                OrganizationId = organizationGuid,
                AddressTypeCode = "PRIMARY_ADDRESS",
                Address1 = request.Address1,
                Address2 = request.Address2,
                Address3 = request.Address3,
                City = request.City,
                State = request.State,
                Country = request.Country,
                NearestLandMark = request.NearestLandMark,
                PinCode = request.PinCode,
                Location = request.Location,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
            };
            await context.AddressEntity.InsertOneAsync(session,addressEntity, cancellationToken: cancellationToken);
            var successDtoOrganization = new SucessDtoIdentityOrganization
            {
                OrganizationId = organizationIdentityEntity.OrganizationSystemId,
                OrganizationName = organizationIdentityEntity.OrganizationSystemId
            };
            return new Result<SucessDtoIdentityOrganization>(successDtoOrganization, null, "SUCCESS");
        }
        catch (Exception ex)
        {
            return new Result(ErrorTypeConstant.VALIDATION_ERROR, "High",
                [new() { Code = "EXCEPTION_ERROR", Message = ex.Message }]);
        }

       
    }
    
      public async Task<Result> TableDetail(TableOrganizationRequest request, CancellationToken cancellationToken)
    {
        try
        {
           
            var organizationTask = context.OrganizationIdentityEntity
                .Find(x=>x.LocationName=="HO")
                .Project(Builders<OrganizationIdentityEntity>.Projection.Expression(c => new OrganizationIdentityEntity
                {
                    OrganizationId = c.OrganizationGuid,
                    OrganizationName = c.OrganizationName,
                    PrimaryMobileNo = c.PrimaryMobileNo,
                    BusinessTradeId = c.BusinessTradeId,
                    BusinessTypeId = c.BusinessTypeId,
                    OrganizationEmail = c.OrganizationEmail,
                    OrganizationGuid = null,
                    OrganizationSystemId = null,
                    OrganizationTypeSystemCode = null,
                    OrganizationTypeCategoryCode = null,
                    OrganizationAlias = null,
                    OrganizationLegalName = null,
                    OrganizationTypeGroupCode = null,
                    NoOffActiveDevice = c.NoOffActiveDevice ?? 0,
                    NoOffEmployee = c!.NoOffModule ?? 0,
                    LocationName = !string.IsNullOrEmpty(c.LocationName) ? c.LocationName : "Master Organization",
                    NoOffModule = c!.NoOffModule ?? 0,
                    NoOffTeamLeader = c.NoOffTeamLeader ?? 0,
                    
                }))
                .ToListAsync(cancellationToken);
            // Construct query for ContactEntity

            await Task.WhenAll( organizationTask);

           
            var organization = await organizationTask;

            var query = from o in organization
                select new TableOrganizationResponse
                {
                    OrganizationId = o.OrganizationId,
                    OrganizationName = o.OrganizationName,
                    PrimaryMobileNo = o.PrimaryMobileNo,
                    NoOffEmployee = o.NoOffEmployee,
                    PrimaryEmail = o.OrganizationEmail,
                    NoOffActiveDevice = o.NoOffActiveDevice ,
                    LocationName = o.LocationName ,
                    NoOffModule = o.NoOffModule ,
                    NoOffTeamLeader = o.NoOffTeamLeader 
                };


            // Get total count before pagination
            var totalCount = query.Count();
            // Apply paging
            var pagedResult = query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var finalResult = pagedResult.Select(x => new TableOrganizationResponse
            {
                OrganizationId = x.OrganizationId,
                OrganizationName = x.OrganizationName,
                PrimaryMobileNo = x.PrimaryMobileNo,
                NoOffEmployee = x.NoOffEmployee,
                PrimaryEmail = x.PrimaryEmail,
                NoOffActiveDevice = x.NoOffActiveDevice ?? 0,
                LocationName = !string.IsNullOrEmpty(x.LocationName) ? x.LocationName : "Master Organization",
                NoOffModule = x!.NoOffModule ?? 0,
                NoOffTeamLeader = x.NoOffTeamLeader ?? 0,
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
            return new Result<List<TableOrganizationResponse>>(finalResult, paginationInfo, "SUCCESS",
                "Data fetched successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
       public async Task<Result> TableChildOrganizationDetail(TableChildOrganizationRequest request, CancellationToken cancellationToken)
    {
        try
        {
           
            var organizationTask = context.OrganizationIdentityEntity
                .Find(x => x.OrganizationGuid == request.OrganizationId ||
                           x.MasterOrganizationGuid == request.OrganizationId)
                .Project(Builders<OrganizationIdentityEntity>.Projection.Expression(c => new OrganizationIdentityEntity
                {
                    OrganizationId = c.OrganizationGuid,
                    OrganizationName = c.OrganizationName,
                    PrimaryMobileNo = c.PrimaryMobileNo,
                    BusinessTradeId = c.BusinessTradeId,
                    BusinessTypeId = c.BusinessTypeId,
                    OrganizationEmail = c.OrganizationEmail,
                    OrganizationGuid = null,
                    OrganizationSystemId = null,
                    OrganizationTypeSystemCode = null,
                    OrganizationTypeCategoryCode = null,
                    OrganizationAlias = null,
                    OrganizationLegalName = null,
                    OrganizationTypeGroupCode = null,
                    NoOffActiveDevice = c.NoOffActiveDevice ?? 0,
                    NoOffEmployee = c!.NoOffModule ?? 0,
                    LocationName = !string.IsNullOrEmpty(c.LocationName) ? c.LocationName : "Master Organization",
                    NoOffModule = c!.NoOffModule ?? 0,
                    NoOffTeamLeader = c.NoOffTeamLeader ?? 0,
                    
                }))
                .ToListAsync(cancellationToken);
            // Construct query for ContactEntity

            await Task.WhenAll( organizationTask);

           
            var organization = await organizationTask;

            var query = from o in organization 
                select new TableOrganizationResponse
                {
                    OrganizationId = o.OrganizationId,
                    OrganizationName = o.OrganizationName,
                    PrimaryMobileNo = o.PrimaryMobileNo,
                    NoOffEmployee = o.NoOffEmployee,
                    PrimaryEmail = o.OrganizationEmail,
                    NoOffActiveDevice = o.NoOffActiveDevice ,
                    LocationName = o.LocationName ,
                    NoOffModule = o.NoOffModule ,
                    NoOffTeamLeader = o.NoOffTeamLeader 
                };


            // Get total count before pagination
            var totalCount = query.Count();
            // Apply paging
            var pagedResult = query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var finalResult = pagedResult.Select(x => new TableOrganizationResponse
            {
                OrganizationId = x.OrganizationId,
                OrganizationName = x.OrganizationName,
                PrimaryMobileNo = x.PrimaryMobileNo,
                NoOffEmployee = x.NoOffEmployee,
                PrimaryEmail = x.PrimaryEmail,
                NoOffActiveDevice = x.NoOffActiveDevice ?? 0,
                LocationName = !string.IsNullOrEmpty(x.LocationName) ? x.LocationName : "Master Organization",
                NoOffModule = x!.NoOffModule ?? 0,
                NoOffTeamLeader = x.NoOffTeamLeader ?? 0,
            }).Where(x=>x.LocationName!="HO").ToList();
            // Create pagination info
            var paginationInfo = new PaginationInfo
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalRecords = totalCount,
                TotalPages = (int)Math.Ceiling((double)totalCount / request.PageSize)
            };
            // Return the result with pagination info
            return new Result<List<TableOrganizationResponse>>(finalResult, paginationInfo, "SUCCESS",
                "Data fetched successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
       public async Task<Result> OrganizationIdentityHeaderDetail(OrganizationHeaderRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var orgProfile = context.OrganizationIdentityEntity.AsQueryable()
                .Where(x => x.OrganizationGuid == request.OrganizationId).Select(x => new OrganizationHeaderResponse
                {
                    OrganizationId = x.OrganizationId,
                    OrganizationName = x.OrganizationName,
                    PrimaryMobileNo = x.PrimaryMobileNo,
                    PrimaryEmail = x.OrganizationEmail,
                    NoOffActiveDevice = x.NoOffActiveDevice ?? 0,
                    NoOffEmployee = x!.NoOffModule ?? 0,
                    LocationName = !string.IsNullOrEmpty(x.LocationName) ? x.LocationName : "Master Organization",
                    NoOffModule = x!.NoOffModule ?? 0,
                    NoOffTeamLeader = x.NoOffTeamLeader ?? 0,
                }).FirstOrDefault();
            return new Result<OrganizationHeaderResponse>(orgProfile, null, "SUCCESS");
        }
        catch (Exception ex)
        {
            return await Task.FromResult(new Result(
                "INTERNAL_SERVER_ERROR",
                "High",
                new List<ResponseDetails>
                {
                    new() { Code = "INTERNAL_SERVER_ERROR", Message = ex.Message }
                }
            ));
        }
    }
    public Task<Result> AutoCompleteOrganizationQuery(AutoCompleteOrganizationRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var searchKey = request.SearchKey?.ToLower() ?? "";
            var contactCategoryQuery = context.OrganizationIdentityEntity.AsQueryable()
                .Where(x => string.IsNullOrEmpty(request.SearchKey) ||
                            (x.OrganizationName != null &&
                             Regex.IsMatch(x.OrganizationName, searchKey, RegexOptions.IgnoreCase)) ||
                            (x.OrganizationName != null &&
                             Regex.IsMatch(x.PrimaryMobileNo, searchKey, RegexOptions.IgnoreCase)) ||
                            (x.GstNo != null &&
                             Regex.IsMatch(x.OrganizationEmail, searchKey, RegexOptions.IgnoreCase)))
                .Select(x => new AutoCompleteOrganizationResponse
                {
                    OrganizationId = x.OrganizationId,
                    OrganizationName = x.OrganizationName,
                    LocationName = x.LocationName,
                    GstNo = x.GstNo
                })
                .ToList();
            return Task.FromResult<Result>(new Result<List<AutoCompleteOrganizationResponse>>(contactCategoryQuery,
                "SUCCESS",
                "Category created successfully"));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}