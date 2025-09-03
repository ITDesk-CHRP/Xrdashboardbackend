using System.Security.Claims;
using MongoDB.Driver;
using Vrms.Common.Entity.Identity.DeviceManager;
using Vrms.Common.Error.Result;

namespace Vrms.Device.Infrastructure.Persistence.Repositories.DeviceManagement;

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
    
   
    
}