using System.Security.Claims;
using MongoDB.Driver;
using Vrms.Common.Entity.Identity.DeviceManager;
using Vrms.Common.Error.Result;
using Vrms.Licence.Application.Interface;
using Vrms.Licence.Domain.DTO_s;
using Vrms.Licence.Domain.Interface;
using Vrms.Licence.Domain.Interface.DeviceManagement;
using Vrms.Licence.Domain.Models.Request;

namespace Vrms.Licence.Infrastructure.Persistence.Repositories.DeviceManagement;

public class DeviceManagementRepository(IIdentityDbContext context,IIdentityJwtService _identityJwtService):IDeviceManagementRepository
{
    public async Task<Result> DeviceActivation(DeviceManagementRequest request, IClientSessionHandle session, CancellationToken cancellationToken)
    {
        try
        {
         var noOffDevice=context.DeviceManagerEntity.AsQueryable().AsQueryable().Count(x => x.LicenceKey==request.LicenceKey);  
         var  checkLicenceStatus=context.LicenceIdentityEntity.AsQueryable().FirstOrDefault(x => x.LicenseKey==request.LicenceKey);
         if (checkLicenceStatus == null)
         {
             return new Result<DeviceManagementDtoFile>(null, "ERROR", "Licence Key is not valid");
         }
         var deviceStatus=checkLicenceStatus.NoOffDevice-noOffDevice;
         if (deviceStatus <= 0)
         {
             return new Result<DeviceManagementDtoFile>(null, "ERROR", "No of device is not available");
         }
         string deviceGuid = Guid.NewGuid().ToString();
         DeviceManagerEntity deviceManagerEntity = new DeviceManagerEntity
         {
             DeviceManagerGuid=deviceGuid,
             OrganizationGuid=checkLicenceStatus.OrganizationGuid,
             DeviceId= request.DeviceId,
             LicenceGuid=checkLicenceStatus.LicenseGuid,
             LicenceKey=checkLicenceStatus.LicenseKey,
             TokenCreateDate=DateTime.Now,
             TokenStatus="ACTIVE",
             TokenDeactivateType="NONE",
             TokenDeactivateDate=null
         };
         var loginDto = new DeviceResponseDto
         {
             NoOffDevice = checkLicenceStatus.NoOffDevice,
             NoOffEmployee = checkLicenceStatus.NoOffEmployee,
             NoOffModule = checkLicenceStatus.NoOffModule,
             NoOffTrainer = checkLicenceStatus.NoOffTrainer,
             LicenseGuid = checkLicenceStatus.LicenseGuid,
             LicenseKey = checkLicenceStatus.LicenseKey,
             OrganizationGuid = checkLicenceStatus.OrganizationGuid,
             LicenseCreateDate = checkLicenceStatus.LicenseCreateDate,
             LicenseExpiryDate = checkLicenceStatus.LicenseExpiryDate,
             IsLicenseActive = checkLicenceStatus.IsLicenseActive,
             DeviceId = request.DeviceId,
             DeviceType=request.DeviceType,
             DeviceModalNo=request.DeviceModalNo,
             DeviceSystemId=request.DeviceSystemId,
             IpAddress=request.IpAddress,
         };
         var additionalClaims = new List<Claim> { new("CustomClaim", "CustomValue") };
         var token = _identityJwtService.GenerateDeviceToken(loginDto, additionalClaims);
         deviceManagerEntity.Token = token;
         await context.DeviceManagerEntity.InsertOneAsync(deviceManagerEntity, cancellationToken: cancellationToken);
         var fileDto = new DeviceManagementDtoFile
         {
             LicenceGuid = checkLicenceStatus.LicenseGuid,
             Token = token
         };

         return new Result<DeviceManagementDtoFile>(fileDto, "SUCCESS", "File created successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    
    public async Task<Result> TableDetail(TableDeviceManagementRequest request, CancellationToken cancellationToken)
    {
        try
        {
            // Fetch data asynchronously from MongoDB
            var fileDetail = await context.DeviceManagerEntity
                .Find(x=>x.OrganizationGuid == request.OrganizationId)
                .Project(c => new DeviceManagementResponse
                {
                    id = c.Id.ToString(),
                    DeviceId = c.DeviceId,
                    DeviceGuid = c.DeviceManagerGuid,
                    DeviceType = c.DeviceType,
                    TokenCreateDate = c.TokenCreateDate,
                    DeviceStatus = c.TokenStatus,
                    Token = c.Token,
                    LicenceKey = c.LicenceKey,
                    
                })
                .ToListAsync(cancellationToken);

            // Get total count dynamically
            int totalCount = fileDetail.Count;

            // Apply pagination
            var pagedResult = fileDetail
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            // Pagination info
            var paginationInfo = new PaginationInfo
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalRecords = totalCount,
                TotalPages = (int)Math.Ceiling((double)totalCount / request.PageSize)
            };

            return new Result<List<DeviceManagementResponse>>(pagedResult, paginationInfo, "SUCCESS",
                "Data fetched successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    
}