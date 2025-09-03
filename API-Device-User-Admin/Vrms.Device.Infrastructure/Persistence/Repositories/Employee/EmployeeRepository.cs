using MongoDB.Bson;
using MongoDB.Driver;
using Newtonsoft.Json;
using Vrms.Common.Entity.Customer;
using Vrms.Common.Entity.DataSync;
using Vrms.Common.Entity.Master;
using Vrms.Common.Entity.System;
using Vrms.Common.Error.Result;
using Vrms.Common.Models.Common;
using Vrms.Device.Domain.DTO_s.Employee;
using Vrms.Device.Domain.Interface;
using Vrms.Device.Domain.Interface.Employee;
using Vrms.Device.Domain.Models.master;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace Vrms.Device.Infrastructure.Persistence.Repositories.Employee;

public class EmployeeRepository(IDeviceDbContext context) : IEmployeeRepository
{
    public async Task<Result> OfflineUploadAsync(EmployeeOfflineRequest request, IClientSessionHandle session,
        CancellationToken cancellationToken)
    {
         try
         {
             var checkEmployeeId = await context.EmployeeMasterIdentityEntity
                 .Find(x => x.EmployeeUniqueCode == request.EmployeeUniqueCode)
                 .SingleOrDefaultAsync(cancellationToken);
             if (checkEmployeeId != null)
             {
                 var typeDtoo = new SuccessUplaodDtoEmployee
                 {
                     EmployeeUniqId = request.EmployeeUniqId,
                     EmployeeCode = request.EmployeeCode,
                     Status = "DUPLICATE_RECORD"
                 };
                 return new Result<SuccessUplaodDtoEmployee>(typeDtoo, "SUCCESS", "Employee Uploaded successfully");
             }

             var empCode=context.SystemConfigEntity.Find(x => x.SystemDesignationCode == request.SystemUserType).FirstOrDefault();
             string newEmployeeCode = $"{empCode.PrefixCode}{empCode.PrefixVal:D5}"; // Formats to EMP-00001, EMP-00002, etc.
             if (string.IsNullOrEmpty(request.EmployeeUniqueCode))
             {
                 request.EmployeeUniqueCode = newEmployeeCode;
             }
             request.UserLoginId = newEmployeeCode;
             request.EmployeeCode = newEmployeeCode;
             request.UserLoginId = request.EmployeeCode;
             EmployeeMasterIdentityEntity employeeMaster = new EmployeeMasterIdentityEntity
             {
                 EmployeeUniqId = request.EmployeeUniqId,
                 EmployeeCode = request.EmployeeCode,
                 EmployeeType = request.EmployeeType,
                 EmailId = request.EmailId,
                 MobileNumber = request.MobileNumber,
                 DepartmentUniqId = request.DesignationUniqId,
                 DesignationUniqId = request.DesignationUniqId,
                 LicenseGuid = request.LicenseGuid,
                 FirstName = request.FirstName,
                 LastName = request.LastName,
                 UserLoginId = request.UserLoginId,
                 Country = request.Country,
                 State = request.State,
                 City = request.City,
                 Aadharcard = request.Aadharcard,
                 PreferredLanguage = request.PreferredLanguage,
                 EmployeeUniqueCode = request.EmployeeUniqueCode,
                 SystemUserType = request.SystemUserType,
                 CompanyUniqId = null,
             };
             await context.EmployeeMasterIdentityEntity.InsertOneAsync(employeeMaster, cancellationToken: cancellationToken);
             DataSyncEntity dataSyncEntity = new DataSyncEntity
             {
                 SyncMode = "ONLINE",
                 SyncTableName = "EmployeeMaster",
                 SyncData = JsonConvert.SerializeObject(request, Formatting.Indented),
                 SyncStatus = "SUCESS",
                 SyncRequest = DateTime.Now,
                 SyncCompleted = DateTime.Now,
                 SyncType = "INSERT"
             };
             await context.DataSyncEntity.InsertOneAsync(dataSyncEntity, cancellationToken: cancellationToken);
             var filter =
                 Builders<SystemConfigEntity>.Filter.Eq(x => x.SystemDesignationCode,
                     request.SystemUserType);
             var update = Builders<SystemConfigEntity>.Update
                 .Set(x => x.PrefixVal, empCode.PrefixVal + 1);
             await context.SystemConfigEntity.UpdateOneAsync( filter, update,
                 cancellationToken: cancellationToken);
             var typeDto = new SuccessUplaodDtoEmployee
             {
                 EmployeeUniqId = request.EmployeeUniqId,
                 EmployeeCode = request.EmployeeCode,
                 Status = "UPLOADED"
             };
             return new Result<SuccessUplaodDtoEmployee>(typeDto, "SUCCESS", "Employee Uploaded successfully");
         }
         catch (Exception e)
         {
             return new Result(
                 ErrorTypeConstant.VALIDATION_ERROR,
                 "ERROR",
                 [
                     new ResponseDetails
                         { Code = ErrorTypeConstant.INTERNAL_SERVER_ERROR, Message = e.Message }
                 ]
             );
         }
    }

    public async Task<Result> TableDetail(TableEmployeeRequest request, CancellationToken cancellationToken)
    {
          try
          {
              var filterBuilder = Builders<EmployeeMasterIdentityEntity>.Filter;
              var filters = filterBuilder.Empty;
              // Deserializing search parameters if present
              // if (request.SearchColumn != null && request.SearchColumn != "all" && request.SearchColumn.Length > 3)
              // {
              //     var searchParamsName = JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColumn);
              //     if (searchParamsName.Count != 0)
              //         foreach (var searchFilter in from param in searchParamsName
              //                  where !string.IsNullOrEmpty(param.matchColumn) &&
              //                        !string.IsNullOrEmpty(param.matchValue)
              //                  let searchColumn = param.matchColumn.ToLower()
              //                  let searchValue = param.matchValue.Trim()
              //                  select searchColumn switch
              //                  {
              //                      "global" => filterBuilder.Or(
              //                          filterBuilder.Regex("CategoryName",
              //                              new BsonRegularExpression(searchValue, "i")),
              //                          filterBuilder.Regex("IsActive", new BsonRegularExpression(searchValue, "i"))
              //                      ),
              //                      "categoryName" => filterBuilder.Regex("CategoryName",
              //                          new BsonRegularExpression(searchValue, "i")),
              //                      "isactive" => filterBuilder.Regex("IsActive",
              //                          new BsonRegularExpression(searchValue, "i")),
              //                      _ => filters
              //                  })
              //             filters = filterBuilder.And(filters, searchFilter);
              // }
              var departmentTask = context.DepartmentEntity
                  .Find(_ => true)
                  .Project(Builders<DepartmentEntity>.Projection.Expression(c => new DepartmentEntity()
                  {
                      DepartmentUniqId = c.DepartmentUniqId,
                      DepartmentName = c.DepartmentName,
                  }))
                  .ToListAsync(cancellationToken);
              var designationTask = context.DesignationEntity
                  .Find(_ => true)
                  .Project(Builders<DesignationEntity>.Projection.Expression(c => new DesignationEntity()
                  {
                      DesignationUniqId = c.DesignationUniqId,
                      DesignationName = c.DesignationName,
                  }))
                  .ToListAsync(cancellationToken);
              var employeeTask = context.EmployeeMasterIdentityEntity
                  .Find(x=>x.SystemUserType==request.SystemUserType)
                  .Project(Builders<EmployeeMasterIdentityEntity>.Projection.Expression(c => new EmployeeMasterIdentityEntity
                  {
                      EmployeeUniqId = c.EmployeeUniqId,
                      EmployeeCode = c.EmployeeCode,
                      EmployeeType = c.EmployeeType,
                      EmailId = c.EmailId,
                      MobileNumber = c.MobileNumber,
                      DesignationUniqId = c.DesignationUniqId,
                      DepartmentUniqId = c.DepartmentUniqId,
                      LicenseGuid = c.LicenseGuid,
                      FirstName = c.FirstName,
                      LastName = c.LastName,
                      MiddleName=c.MiddleName,
                      UserLoginId = c.UserLoginId,
                      Continent=c.Continent,
                      Country = c.Country,
                      State = c.State,
                      City = c.City,
                      Aadharcard = c.Aadharcard,
                      PreferredLanguage = c.PreferredLanguage,
                      EmployeeUniqueCode = c.EmployeeUniqueCode,
                      CompanyUniqId = null,
                      AccountIsActive = c.AccountIsActive,
                      SystemUserType = c.SystemUserType,
                      AccountIsVerified = c.AccountIsVerified,
                      AccountIsLocked = c.AccountIsLocked,
                      ManagerGuid = c.ManagerGuid,
                      EmployeeId = c.EmployeeId,
                      

                  }))
                  .ToListAsync(cancellationToken);
              // Construct query for ContactEntity

              await Task.WhenAll(departmentTask, designationTask, employeeTask);

              var department = await departmentTask;
              var designation = await designationTask;
              var employee = await employeeTask;

              var query = from o in employee
                  join bt in designation on o.DesignationUniqId equals bt.DesignationUniqId into bbt
                  from bt in bbt.DefaultIfEmpty()
                  join bti in department on o.DepartmentUniqId equals bti.DepartmentUniqId into bbti
                  from bti in bbti.DefaultIfEmpty()
                  select new TableEmployeeResponse
                  {
                      EmployeeUniqId = o.EmployeeUniqId,
                      EmployeeCode = o.EmployeeCode,
                      EmployeeType=o.EmployeeType,
                      FirstName= o.FirstName,
                      LastName = o.LastName,
                      MiddleName=o.MiddleName,
                      EmailId = o.EmailId,
                      MobileNumber = o.MobileNumber,
                      UserLoginId = o.UserLoginId,
                      LicenseGuid = o.LicenseGuid,
                      Department = bti != null && bti.DepartmentName != "" ? bti.DepartmentName : null,
                      Designation = bt != null && bt.DesignationName != "" ? bt.DesignationName : null,
                      DepartmentUniqId = bti != null && bti.DepartmentUniqId != "" ? bti.DepartmentUniqId : null,
                      DesignationUniqId = bt != null && bt.DesignationUniqId != "" ? bt.DesignationUniqId : null,
                      Continent = o != null && o.Continent != "" ? o.Continent : null,
                      Country = o != null && o.Country != "" ? o.Country : null,
                      State = o != null && o.State != "" ? o.State : null,
                      City = o != null && o.City != "" ? o.City : null,
                      Aadharcard = o != null && o.Aadharcard != "" ? o.Aadharcard : null,
                      PreferredLanguage = o != null && o.PreferredLanguage != "" ? o.PreferredLanguage : null,
                      EmployeeUniqueCode = o != null && o.EmployeeUniqueCode != "" ? o.EmployeeUniqueCode : null,
                      SystemUserType = o.SystemUserType,
                      AccountIsActive =   o.AccountIsActive ,
                      AccountIsVerified = o.AccountIsVerified,
                      AccountIsLocked = o.AccountIsLocked,
                  };


              // Get total count before pagination
              var totalCount = query.Count();
              // Apply paging
              var pagedResult = query
                  .Skip((request.PageNumber - 1) * request.PageSize)
                  .Take(request.PageSize)
                  .ToList();

              var finalResult = pagedResult.Select(x => new TableEmployeeResponse
              {
                  EmployeeUniqId = x.EmployeeUniqId,
                  EmployeeCode = x.EmployeeCode,
                  EmployeeType = x.EmployeeType,
                  FirstName = x.FirstName,
                  MiddleName=x.MiddleName,
                  LastName = x.LastName,
                  EmailId = x.EmailId,
                  MobileNumber = x.MobileNumber,
                  UserLoginId = x.UserLoginId,
                  LicenseGuid = x.LicenseGuid,
                  Designation = x.Designation,
                  Department = x.Department,
                  DepartmentUniqId = x.DepartmentUniqId,
                  DesignationUniqId = x.DesignationUniqId,
                  Continent = x.Continent,
                  AccountIsActive = x.AccountIsActive,
                  AccountIsVerified = x.AccountIsVerified,
                  AccountIsLocked = x.AccountIsLocked,
                  Country = x.Country,
                  State = x.State,
                  City = x.City,
                  Aadharcard = x.Aadharcard,
                  PreferredLanguage = x.PreferredLanguage,
                  EmployeeUniqueCode = x.EmployeeUniqueCode,
                  SystemUserType = x.SystemUserType,
                  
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
              return new Result<List<TableEmployeeResponse>>(finalResult, paginationInfo, "SUCCESS",
                  "Data fetched successfully");
          }
          catch (Exception e)
          {
              return new Result(
                  ErrorTypeConstant.VALIDATION_ERROR,
                  "ERROR",
                  [
                      new ResponseDetails
                          { Code = ErrorTypeConstant.INTERNAL_SERVER_ERROR, Message = e.Message }
                  ]
              );
          }
    }
}