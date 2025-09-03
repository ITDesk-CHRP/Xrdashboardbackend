using System.Text.RegularExpressions;
using MongoDB.Bson;
using MongoDB.Driver;
using Newtonsoft.Json;
using Vrms.Common.Entity.Customer;
using Vrms.Common.Entity.DataSync;
using Vrms.Common.Entity.Master;
using Vrms.Common.Entity.System;
using Vrms.Common.Error.Result;
using Vrms.Common.Models.Common;
using Vrms.Customer.Domain.DTO_s.Employee;
using Vrms.Customer.Domain.DTO_s.Master.Department;
using Vrms.Customer.Domain.Interface;
using Vrms.Customer.Domain.Interface.Employee;
using Vrms.Customer.Domain.Interface.master;
using Vrms.Customer.Domain.Models.master;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace Vrms.Customer.Infrastructure.Persistence.Repositories.Employee;

public class EmployeeRepository(ICustomerDbContext context) : IEmployeeRepository
{
    public async Task<Result> CreateAsync(EmployeeMasterIdentityEntity request,
        IClientSessionHandle session,
        CancellationToken cancellationToken)
    {
        try
        {
            var checkEmployeeId = await context.EmployeeMasterIdentityEntity
                .Find(x => x.EmployeeUniqueCode == request.EmployeeUniqueCode)
                .SingleOrDefaultAsync(cancellationToken);
            if (checkEmployeeId != null)
                return new Result(
                    ErrorTypeConstant.VALIDATION_ERROR,
                    "WARNING",
                    [
                        new ResponseDetails
                            { Code = ErrorTypeConstant.VALIDATION_ERROR, Message = "Employee Unique Code already exists" }
                    ]
                );
            var EmpCode=context.SystemConfigEntity.Find(x => x.SystemDesignationCode == request.SystemUserType).FirstOrDefault();
            string newEmployeeCode = $"{EmpCode.PrefixCode}{EmpCode.PrefixVal:D5}"; // Formats to EMP-00001, EMP-00002, etc.
            if (string.IsNullOrEmpty(request.EmployeeUniqueCode))
            {
                request.EmployeeUniqueCode = newEmployeeCode;
            }
            request.UserLoginId = newEmployeeCode;
           // request.EmployeeCode = newEmployeeCode;
            request.UserLoginId = newEmployeeCode;
            await context.EmployeeMasterIdentityEntity.InsertOneAsync(request, cancellationToken: cancellationToken);
            DataSyncEntity dataSyncEntity = new DataSyncEntity
            {
                SyncMode = "ONLINE",
                SyncTableName = "EmployeeMaster",
                SyncData = JsonConvert.SerializeObject(request, Formatting.Indented),
                SyncStatus = "PENDING",
                SyncRequest = DateTime.Now,
                SyncType = "INSERT"
            };
            await context.DataSyncEntity.InsertOneAsync(dataSyncEntity, cancellationToken: cancellationToken);
            var filter =
                Builders<SystemConfigEntity>.Filter.Eq(x => x.SystemDesignationCode,
                    request.SystemUserType);
            var update = Builders<SystemConfigEntity>.Update
                .Set(x => x.PrefixVal, EmpCode.PrefixVal + 1);
            await context.SystemConfigEntity.UpdateOneAsync( filter, update,
                cancellationToken: cancellationToken);
            var typeDto = new SuccessDtoEmployee
            {
                EmployeeId = request.EmployeeUniqId,
                EmployeeName = request.FirstName
            };
            return new Result<SuccessDtoEmployee>(typeDto, "SUCCESS", "Employee created successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        
    }

    public async Task<Result> UploadAsync(EmployeeMasterIdentityEntity request, 
        CancellationToken cancellationToken)
    {
        try
        {
            var departmentId = await context.DepartmentEntity
                .Find(x => x.DepartmentName == request.DepartmentUniqId)
                .SingleOrDefaultAsync(cancellationToken);
            if (departmentId == null)
            {
                request.CreatedBy = request.CreatedBy;
                request.SessionId = request.SessionId;
                DepartmentEntity departmentEntity = new DepartmentEntity
                {
                    DepartmentUniqId = request.DepartmentUniqId,
                    // DepartmentId = request.DepartmentId,
                    DepartmentName = request.DepartmentUniqId,
                    CreatedBy = request.CreatedBy,
                    CreatedOn = DateTime.UtcNow,
                    SessionId = request.SessionId,
                };
                //var department = mapper.Map<DepartmentEntity>(request);
                await context.DepartmentEntity.InsertOneAsync(departmentEntity, cancellationToken: cancellationToken);
                request.DepartmentUniqId = departmentEntity.DepartmentUniqId;
            }
            else
            {
                request.DepartmentUniqId = departmentId.DepartmentId;
            }
            var designationId = await context.DesignationEntity
                .Find(x => x.DesignationName == request.DesignationUniqId)
                .SingleOrDefaultAsync(cancellationToken);
            if (designationId == null)
            {
                request.CreatedBy = request.CreatedBy;
                request.SessionId = request.SessionId;
                DesignationEntity designationEntity = new DesignationEntity
                {
                    DesignationName = request.DesignationUniqId,
                    CreatedBy = request.CreatedBy,
                    SessionId = request.SessionId,
                };
                //var department = mapper.Map<DepartmentEntity>(request);
                await context.DesignationEntity.InsertOneAsync(designationEntity, cancellationToken: cancellationToken);
                request.DesignationUniqId = designationEntity.DesignationUniqId;
            }
            else
            {
                request.DesignationUniqId = designationId.DesignationId;
            }
            var EmpCode=context.SystemConfigEntity.Find(x => x.SystemDesignationCode == request.SystemUserType).FirstOrDefault();
            string newEmployeeCode = $"{EmpCode.PrefixCode}{EmpCode.PrefixVal:D5}"; // Formats to EMP-00001, EMP-00002, etc.
            if (string.IsNullOrEmpty(request.EmployeeUniqueCode))
            {
                request.EmployeeUniqueCode = newEmployeeCode;
            }
            // Generate new Employee Code
            // Assign the generated Employee Code to the request
            request.EmployeeCode = newEmployeeCode;
            request.UserLoginId = request.EmployeeCode;
            await context.EmployeeMasterIdentityEntity.InsertOneAsync(request, cancellationToken: cancellationToken);
            DataSyncEntity dataSyncEntity = new DataSyncEntity
            {
                SyncMode = "ONLINE",
                SyncTableName = "EmployeeMaster",
                SyncData = JsonConvert.SerializeObject(request, Formatting.Indented),
                SyncStatus = "PENDING",
                SyncRequest = DateTime.Now,
                SyncType = "INSERT"
            };
            await context.DataSyncEntity.InsertOneAsync(dataSyncEntity, cancellationToken: cancellationToken);
            var filter =
                Builders<SystemConfigEntity>.Filter.Eq(x => x.SystemDesignationCode,
                    request.SystemUserType);
            var update = Builders<SystemConfigEntity>.Update
                .Set(x => x.PrefixVal, EmpCode.PrefixVal + 1);
            await context.SystemConfigEntity.UpdateOneAsync( filter, update,
                cancellationToken: cancellationToken);
            var typeDto = new SuccessDtoEmployee
            {
                EmployeeId = request.EmployeeUniqId,
                EmployeeName = request.FirstName
            };
            return new Result<SuccessDtoEmployee>(typeDto, "SUCCESS", ""+request.SystemUserType+" created successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    // public Task<Result> Autocomplete(AutoCompleteDepartmentRequest request,
    //     CancellationToken cancellationToken)
    // {
    //    
    // }
    //
    public async Task<Result> UpdateAsync(EmployeeMasterIdentityEntity request, 
        CancellationToken cancellationToken)
    {
        try
        {
            var checkEmployeeExist = await context.EmployeeMasterIdentityEntity
                .Find(x => x.EmployeeUniqId == request.EmployeeUniqId)
                .SingleOrDefaultAsync(cancellationToken);
            if (checkEmployeeExist == null)
                return new Result(
                    ErrorTypeConstant.VALIDATION_ERROR,
                    "WARNING",
                    [
                        new ResponseDetails
                            { Code = ErrorTypeConstant.VALIDATION_ERROR, Message = "Employee Not Exist  exists" }
                    ]
                );
            var filter =
                Builders<EmployeeMasterIdentityEntity>.Filter.Eq(x => x.EmployeeUniqId,
                    request.EmployeeUniqId);
            // var oldCategory = await context.DepartmentEntity.Find(filter)
            //     .FirstOrDefaultAsync(cancellationToken);
            // if (oldCategory == null)
            //     return new Result(
            //         ErrorTypeConstant.VALIDATION_ERROR,
            //         "WARNING",
            //         [new ResponseDetails { Code = ErrorTypeConstant.VALIDATION_ERROR, Message = "Trade Not Found" }]
            //     );
            var update = Builders<EmployeeMasterIdentityEntity>.Update
                .Set(x => x.EmployeeType, request.EmployeeType)
                .Set(x => x.FirstName, request.FirstName)
                .Set(x => x.LastName, request.LastName)
                .Set(x => x.EmailId, request.EmailId)
                .Set(x => x.MobileNumber, request.MobileNumber)
                .Set(x => x.DesignationUniqId, request.DesignationUniqId)
                .Set(x => x.DepartmentUniqId, request.DepartmentUniqId)
                .Set(x => x.Aadharcard, request.Aadharcard)
                .Set(x => x.State, request.State)
                .Set(x => x.City, request.City)
                .Set(x => x.PreferredLanguage, request.PreferredLanguage)
                .Set(x => x.LastModifiedBy, request.CreatedBy)
                .Set(x => x.LastModifiedOn, DateTime.Now)
                .Set(x => x.SessionId, request.SessionId);
            await context.EmployeeMasterIdentityEntity.UpdateOneAsync( filter, update,
                cancellationToken: cancellationToken);
            DataSyncEntity dataSyncEntity = new DataSyncEntity
            {
                SyncMode = "ONLINE",
                SyncTableName = "EmployeeMaster",
                SyncData = JsonConvert.SerializeObject(request, Formatting.Indented),
                SyncStatus = "PENDING",
                SyncRequest = DateTime.Now,
                SyncType = "UPDATE"
            };
            await context.DataSyncEntity.InsertOneAsync(dataSyncEntity, cancellationToken: cancellationToken);
            var departmentDto = new SuccessDtoEmployee
            {
                EmployeeId = request.EmployeeUniqId,
                EmployeeName = request.FirstName
            };
            return new Result<SuccessDtoEmployee>(departmentDto, "SUCCESS", ""+request.SystemUserType+"  update successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    //
    // public async Task<Result> DeleteAsync(DeleteDepartmentRequest request, IClientSessionHandle session,
    //     CancellationToken cancellationToken)
    // {
    //     try
    //     {
    //         var deleteFilter =
    //             Builders<DepartmentEntity>.Filter.Eq(x => x.DepartmentId,
    //                 request.DepartmentId);
    //         if (deleteFilter == null)
    //             return new Result(
    //                 ErrorTypeConstant.VALIDATION_ERROR,
    //                 "WARNING",
    //                 [new ResponseDetails { Code = ErrorTypeConstant.VALIDATION_ERROR, Message = "Trade Not Found" }]
    //             );
    //         var deleteResult = context.DepartmentEntity
    //             .DeleteOne(session, deleteFilter, cancellationToken: cancellationToken);
    //         var departmentDto = new SucessDtoDepartment
    //         {
    //             DepartmentId = request.DepartmentId,
    //             DepartmentName = ""
    //         };
    //         return new Result<SucessDtoDepartment>(departmentDto, "SUCCESS", "Trade deleted successfully");
    //     }
    //     catch (Exception e)
    //     {
    //         Console.WriteLine(e);
    //         throw;
    //     }
    // }
    //
    public async Task<Result> TableDetail(TableEmployeeRequest request, CancellationToken cancellationToken)
    {
          try
{
   var filterBuilder = Builders<EmployeeMasterIdentityEntity>.Filter;
var filters = filterBuilder.Empty;

if (!string.IsNullOrEmpty(request.SearchColumn) && request.SearchColumn != "all" && request.SearchColumn.Length > 3)
{
    var searchParamsName = JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColumn);

    if (searchParamsName?.Count > 0)
    {
        foreach (var searchFilter in searchParamsName)
        {
            if (!string.IsNullOrEmpty(searchFilter.matchColumn) && !string.IsNullOrEmpty(searchFilter.matchValue))
            {
                var searchColumn = searchFilter.matchColumn.ToLower();
                var searchValue = searchFilter.matchValue.Trim();

                var regex = new BsonRegularExpression($".*{Regex.Escape(searchValue)}.*", "i");

                filters = searchColumn switch
                {
                    "global" => filterBuilder.Or(
                        filterBuilder.Regex(nameof(EmployeeMasterIdentityEntity.EmailId), regex),
                        filterBuilder.Regex(nameof(EmployeeMasterIdentityEntity.MobileNumber), regex),
                        filterBuilder.Regex(nameof(EmployeeMasterIdentityEntity.EmployeeCode), regex),
                        filterBuilder.Regex(nameof(EmployeeMasterIdentityEntity.FirstName), regex),
                        filterBuilder.Regex(nameof(EmployeeMasterIdentityEntity.LastName), regex),
                        filterBuilder.Regex(nameof(EmployeeMasterIdentityEntity.UserLoginId), regex),
                        filterBuilder.Regex(nameof(EmployeeMasterIdentityEntity.State), regex),
                        filterBuilder.Regex(nameof(EmployeeMasterIdentityEntity.City), regex),
                        filterBuilder.Regex(nameof(EmployeeMasterIdentityEntity.PreferredLanguage), regex),
                        filterBuilder.Regex(nameof(EmployeeMasterIdentityEntity.EmployeeType), regex),
                        filterBuilder.Regex(nameof(EmployeeMasterIdentityEntity.IsActive), regex)
                    ),
                    "emailid" => filterBuilder.Regex(nameof(EmployeeMasterIdentityEntity.EmailId), regex),
                    "mobilenumber" => filterBuilder.Regex(nameof(EmployeeMasterIdentityEntity.MobileNumber), regex),
                    "employeecode" => filterBuilder.Regex(nameof(EmployeeMasterIdentityEntity.EmployeeCode), regex),
                    "userloginid" => filterBuilder.Regex(nameof(EmployeeMasterIdentityEntity.UserLoginId), regex),
                    "isactive" => filterBuilder.Regex(nameof(EmployeeMasterIdentityEntity.IsActive), regex),
                    _ => filters
                };
            }
        }
    }
}

    // **NEW: Apply Department and Designation Filters if Provided**
    if (!string.IsNullOrEmpty(request.DepartmentId))
    {
        filters = filterBuilder.And(filters, filterBuilder.Eq(x => x.DepartmentUniqId, request.DepartmentId));
    }

    if (!string.IsNullOrEmpty(request.DesignationId))
    {
        filters = filterBuilder.And(filters, filterBuilder.Eq(x => x.DesignationUniqId, request.DesignationId));
    }
    if (!string.IsNullOrEmpty(request.SystemUserType))
    {
        filters = filterBuilder.And(filters, filterBuilder.Eq(x => x.SystemUserType, request.SystemUserType));
    }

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

    // **Apply filters dynamically in MongoDB query**
    var employeeTask = context.EmployeeMasterIdentityEntity
        .Find(filters) // <-- Applying dynamic filters here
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
            UserLoginId = c.UserLoginId,
            EmployeeUniqueCode = c.EmployeeUniqueCode,
            City = c.City,
            State = c.State,
            Country = c.Country,
            Aadharcard = c.Aadharcard,
            PreferredLanguage = c.PreferredLanguage,
            CompanyUniqId = null,
            SystemUserType=c.SystemUserType
        }))
        .ToListAsync(cancellationToken);

    // Execute all tasks concurrently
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
            EmployeeType = o.EmployeeType,
            FirstName = o.FirstName,
            LastName = o.LastName,
            EmailId = o.EmailId,
            MobileNumber = o.MobileNumber,
            UserLoginId = o.UserLoginId,
            LicenseGuid = o.LicenseGuid,
            Designation = bt != null && bt.DesignationName != "" ? bt.DesignationName : null,
            Department = bti != null && bti.DepartmentName != "" ? bti.DepartmentName : null,
            State = o.State,
            City = o.City,
            DesignationId = bt != null && bt.DesignationId != "" ? bt.DesignationId : null,
            DepartmentId = bti != null && bti.DepartmentId != "" ? bti.DepartmentId : null,
            Aadharcard = o.Aadharcard,
            PreferredLanguage = o.PreferredLanguage,
            SystemUserType=o.SystemUserType
        };

    // Get total count before pagination
    var totalCount = query.Count();

    // Apply pagination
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
        LastName = x.LastName,
        EmailId = x.EmailId,
        MobileNumber = x.MobileNumber,
        UserLoginId = x.UserLoginId,
        LicenseGuid = x.LicenseGuid,
        Designation = x.Designation,
        Department = x.Department,
        State = x.State,
        City = x.City,
        DesignationId = x.DesignationId,
        DepartmentId = x.DepartmentId,
        Aadharcard = x.Aadharcard,
        PreferredLanguage = x.PreferredLanguage,
        SystemUserType = x.SystemUserType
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
    Console.WriteLine(e);
    throw;
}
    }

    public async Task<Result> EditDetail(EditEmployeeRequest tableEmployeeRequest, CancellationToken cancellationToken)
    {
        try
        {
                var empDetail=context.EmployeeMasterIdentityEntity.Find(x => x.EmployeeUniqId == tableEmployeeRequest.EmployeeGuid).FirstOrDefault();
                EmployeeDetailsDto employeeDetailsDto = new EmployeeDetailsDto
                {
                    EmployeeUniqId = empDetail.EmployeeUniqId,
                    EmailId = empDetail.EmailId,
                    MobileNumber = empDetail.MobileNumber,
                    FirstName = empDetail.FirstName,
                    LastName = empDetail.LastName,
                    EmployeeType = empDetail.EmployeeType,
                    UserLoginId = empDetail.UserLoginId,
                    DepartmentUniqId = empDetail.DepartmentUniqId,
                    DesignationUniqId = empDetail.DesignationUniqId,
                    Country = empDetail.Country,
                    State = empDetail.State,
                    City = empDetail.City,
                    Aadharcard = empDetail.Aadharcard,
                    PreferredLanguage = empDetail.PreferredLanguage,
                    SystemUserType = empDetail.SystemUserType,
                    
                };
                return new Result<EmployeeDetailsDto>(employeeDetailsDto, "SUCCESS", "Contact created successfully");
               // return new Result<EmployeeDetailsDto>(employeeDetailsDto, "SUCCESS", "Employee created successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}