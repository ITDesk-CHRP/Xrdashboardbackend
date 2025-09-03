using System.Security.Claims;
using MongoDB.Driver;
using Vrms.Common.Dto.Registration;
using Vrms.Common.Entity.Customer;
using Vrms.Common.Entity.Identity.Session;
using Vrms.Common.Entity.Identity.UserManagement;
using Vrms.Common.Error.Result;
using Vrms.Common.Models.Identity.User;
using Vrms.Licence.Application.Interface;
using Vrms.Licence.Domain.Interface;
using Vrms.Licence.Domain.Interface.TrainerManagement;
using Vrms.Licence.Domain.Interface.User;
using Vrms.Licence.Domain.Models.Request;

namespace Vrms.Licence.Infrastructure.Persistence.Repositories.TrainerManagement;

public class TrainerManagementRepository(
    IIdentityDbContext context,
    IPasswordService passwordService,
    IIdentityJwtService _IdentityJwtService)
    : ITrainerManagementRepository
{
    // private readonly IMongoCollection<EmployeeMasterIdentityEntity> _employeeMasterIdentityEntity;
    public async Task<Result> Create(EmployeeMasterIdentityEntity request,
        IClientSessionHandle session,
        CancellationToken cancellationToken, string OrganizationGuid)
    {
        try
        {
         var databaseDetail = context.LicenceIdentityEntity.AsQueryable()
            .FirstOrDefault(x => x.OrganizationGuid == OrganizationGuid);

        if (!string.IsNullOrEmpty(databaseDetail.ConnectionString))
        {
            if (string.IsNullOrEmpty(context.ConnectionStrings))
                return new Result(ErrorTypeConstant.VALIDATION_ERROR, "High",
                [
                    new ResponseDetails { Code = "VALIDATION_ERROR", Message = "Invalid connection string" }
                ]);

            if (string.IsNullOrEmpty(databaseDetail.DataBaseName))
                return new Result(ErrorTypeConstant.VALIDATION_ERROR, "High",
                [
                    new ResponseDetails { Code = "VALIDATION_ERROR", Message = "Invalid database" }
                ]);
            try
            {
                var client = new MongoClient(databaseDetail.ConnectionString);
                var database = client.GetDatabase(databaseDetail.DataBaseName);
                var employeeMasterIdentityEntity =
                    database.GetCollection<EmployeeMasterIdentityEntity>("EmployeeMaster");
                var checkExistingUser = await employeeMasterIdentityEntity
                    .Find(x => x.MobileNumber == request.MobileNumber)
                    .SingleOrDefaultAsync(cancellationToken);
                if (checkExistingUser != null)
                    return new Result(ErrorTypeConstant.VALIDATION_ERROR, "High",
                    [
                        new ResponseDetails
                            { Code = "VALIDATION_ERROR", Message = "User Already Exist" }
                    ]);

                await employeeMasterIdentityEntity.InsertOneAsync(request, cancellationToken: cancellationToken);
                var registrationDto = new RegistrationDto
                {
                    UserId = request.EmployeeUniqId,
                    FName = request.FirstName
                };
                return new Result<RegistrationDto>(registrationDto, null, "SUCCESS");
            }
            catch (Exception ex)
            {
                return new Result(ErrorTypeConstant.VALIDATION_ERROR, "High",
                [
                    new ResponseDetails { Code = "VALIDATION_ERROR", Message = ex.Message}
                ]);
            }
        }
        else
        {
            return new Result(ErrorTypeConstant.VALIDATION_ERROR, "High",
            [
                new ResponseDetails { Code = "VALIDATION_ERROR", Message = "Invalid connection string" }
            ]);
        }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
      
    }
}

