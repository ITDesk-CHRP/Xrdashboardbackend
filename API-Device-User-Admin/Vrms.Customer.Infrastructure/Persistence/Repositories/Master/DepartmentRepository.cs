using MongoDB.Bson;
using MongoDB.Driver;
using Newtonsoft.Json;
using Vrms.Common.Entity.DataSync;
using Vrms.Common.Entity.Master;
using Vrms.Common.Error.Result;
using Vrms.Common.Models.Common;
using Vrms.Customer.Domain.DTO_s.Master.Department;
using Vrms.Customer.Domain.Interface;
using Vrms.Customer.Domain.Interface.master;
using Vrms.Customer.Domain.Models.master;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace Vrms.Customer.Infrastructure.Persistence.Repositories.Master;

/// <summary>
/// Handles operations related to the Department entity in the database.
/// </summary>
/// <remarks>
/// This repository provides methods for
public class DepartmentRepository(ICustomerDbContext context) : IDepartmentRepository
{
    /// <summary>
    /// Creates a new department entity in the database.
    /// </summary>
    /// <param name="request">The department entity to be created.</param>
    /// <param name="session">The client session handle for MongoDB
    public async Task<Result> CreateAsync(DepartmentEntity request,
        IClientSessionHandle session,
        CancellationToken cancellationToken)
    {
        var existingCategory = await context.DepartmentEntity
            .Find(x => x.DepartmentName == request.DepartmentName)
            .SingleOrDefaultAsync(cancellationToken);
        if (existingCategory != null)
            return new Result(
                ErrorTypeConstant.VALIDATION_ERROR,
                "WARNING",
                [
                    new ResponseDetails
                        { Code = ErrorTypeConstant.VALIDATION_ERROR, Message = "Department already exists" }
                ]
            );
        await context.DepartmentEntity.InsertOneAsync(request, cancellationToken: cancellationToken);
        DataSyncEntity dataSyncEntity = new DataSyncEntity
        {
            SyncUniqId = request.DepartmentUniqId,
            SyncMode = "ONLINE",
            SyncTableName = "DepartmentMaster",
            SyncData = JsonConvert.SerializeObject(request, Formatting.Indented),
            SyncStatus = "PENDING",
            SyncRequest = DateTime.Now,
            SyncType = "INSERT"
        };
        await context.DataSyncEntity.InsertOneAsync(dataSyncEntity, cancellationToken: cancellationToken);
        var typeDto = new SucessDtoDepartment
        {
            DepartmentUniqId = request.DepartmentUniqId,
            DepartmentName = request.DepartmentName
        };

        return new Result<SucessDtoDepartment>(typeDto, "SUCCESS", "Department created successfully");
    }
    
    
    
    public async Task<Result> UploadAsync(DepartmentEntity request,
        IClientSessionHandle session,
        CancellationToken cancellationToken)
    {
        var existingDepartment = await context.DepartmentEntity
            .Find(x => x.DepartmentName == request.DepartmentName)
            .SingleOrDefaultAsync(cancellationToken);
        if (existingDepartment != null)
            return new Result(
                ErrorTypeConstant.VALIDATION_ERROR,
                "WARNING",
                [
                    new ResponseDetails
                        { Code = ErrorTypeConstant.VALIDATION_ERROR, Message = "Department already exists" }
                ]
            );
        await context.DepartmentEntity.InsertOneAsync(request, cancellationToken: cancellationToken);
        DataSyncEntity dataSyncEntity = new DataSyncEntity
        {
            SyncUniqId = request.DepartmentUniqId,
            SyncMode = "ONLINE",
            SyncTableName = "DepartmentMaster",
            SyncData = JsonConvert.SerializeObject(request, Formatting.Indented),
            SyncStatus = "PENDING",
            SyncRequest = DateTime.Now,
            SyncType = "INSERT"
        };
        await context.DataSyncEntity.InsertOneAsync(dataSyncEntity, cancellationToken: cancellationToken);
        var typeDto = new SucessDtoDepartment
        {
            DepartmentUniqId = request.DepartmentUniqId,
            DepartmentName = request.DepartmentName
        };

        return new Result<SucessDtoDepartment>(typeDto, "SUCCESS", "Department created successfully");
    }

    /// <summary>
    /// Retrieves a list of departments matching the search criteria provided in the request.
    /// </summary>
    /// <param name="request">An object containing the search criteria for department names.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>
    /// A task representing the asynchronous operation. The task result contains a <see cref="Result"/> object
    /// that includes a list of departments matching the search criteria, along with a status message.
    /// </returns>
    public Task<Result> Autocomplete(AutoCompleteDepartmentRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var departmentQuery = context.DepartmentEntity.AsQueryable()
                // .Where(x => x.IsDeleted == 0)
                .Where(x => string.IsNullOrEmpty(request.DepartmentName) ||
                            x.DepartmentName.ToLower().Contains(request.DepartmentName.ToLower()))
                .Select(x => new AutocompleteDtoDepartment
                {
                    DepartmentUniqId = x.DepartmentUniqId,
                    DepartmentName = x.DepartmentName
                })
                .ToList();
            // Return the result as a success response
            return Task.FromResult<Result>(new Result<List<AutocompleteDtoDepartment>>(departmentQuery,
                "SUCCESS",
                "Department created successfully"));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    /// <summary>
    /// Updates an existing department entity in the database based on the provided update request parameters.
    /// </summary>
    /// <param name="request">The request object containing the updated details of the department.</param>
    /// <param name="session">The client session handle associated with the operation to allow transaction management.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="Result"/> object indicating the success or failure of the update operation.</returns>
    public async Task<Result> UpdateAsync(UpdateDepartmentRequest request, IClientSessionHandle session,
        CancellationToken cancellationToken)
    {
        try
        {
            var existingDepartment = await context.DepartmentEntity
                .Find(x => x.DepartmentName == request.DepartmentName)
                .SingleOrDefaultAsync(cancellationToken);
            if (existingDepartment != null)
                return new Result(
                    ErrorTypeConstant.VALIDATION_ERROR,
                    "WARNING",
                    [
                        new ResponseDetails
                            { Code = ErrorTypeConstant.VALIDATION_ERROR, Message = "Department already exists" }
                    ]
                );
            var filter =
                Builders<DepartmentEntity>.Filter.Eq(x => x.DepartmentUniqId,
                    request.DepartmentUniqId);
            var oldCategory = await context.DepartmentEntity.Find(filter)
                .FirstOrDefaultAsync(cancellationToken);
            if (oldCategory == null)
                return new Result(
                    ErrorTypeConstant.VALIDATION_ERROR,
                    "WARNING",
                    [new ResponseDetails { Code = ErrorTypeConstant.VALIDATION_ERROR, Message = "Trade Not Found" }]
                );
            var update = Builders<DepartmentEntity>.Update
                .Set(x => x.DepartmentName, request.DepartmentName)
                .Set(x => x.IsActive, request.IsActive)
                .Set(x => x.LastModifiedBy, request.ModifiedBy)
                .Set(x => x.SessionId, request.SessionId);
            await context.DepartmentEntity.UpdateOneAsync( filter, update,
                cancellationToken: cancellationToken);
            DataSyncEntity dataSyncEntity = new DataSyncEntity
            {
                SyncUniqId = request.DepartmentUniqId,
                SyncMode = "ONLINE",
                SyncTableName = "DepartmentMaster",
                SyncData = JsonConvert.SerializeObject(request, Formatting.Indented),
                SyncStatus = "PENDING",
                SyncRequest = DateTime.Now,
                SyncType = "UPDATE"
            };
            await context.DataSyncEntity.InsertOneAsync(dataSyncEntity, cancellationToken: cancellationToken);
            var departmentDto = new SucessDtoDepartment
            {
                DepartmentUniqId = request.DepartmentUniqId,
                DepartmentName = request.DepartmentName
            };
            return new Result<SucessDtoDepartment>(departmentDto, "SUCCESS", "Type update successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    /// <summary>
    /// Deletes a department from the database based on the specified request.
    /// </summary>
    /// <param name="request">The request containing the
    public async Task<Result> DeleteAsync(DeleteDepartmentRequest request, IClientSessionHandle session,
        CancellationToken cancellationToken)
    {
        try
        {
            var deleteFilter =
                Builders<DepartmentEntity>.Filter.Eq(x => x.DepartmentUniqId,
                    request.DepartmentUniqId);
            if (deleteFilter == null)
                return new Result(
                    ErrorTypeConstant.VALIDATION_ERROR,
                    "WARNING",
                    [new ResponseDetails { Code = ErrorTypeConstant.VALIDATION_ERROR, Message = "Trade Not Found" }]
                );
            var deleteResult = context.DepartmentEntity
                .DeleteOne(session, deleteFilter, cancellationToken: cancellationToken);
            var departmentDto = new SucessDtoDepartment
            {
                DepartmentUniqId = request.DepartmentUniqId,
                DepartmentName = ""
            };
            return new Result<SucessDtoDepartment>(departmentDto, "SUCCESS", "Trade deleted successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<Result> TableDetail(TableDepartmentRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var filterBuilder = Builders<DepartmentEntity>.Filter;
            var filters = filterBuilder.Empty;

            // Deserializing search parameters if present
            if (request.SearchColumn != null && request.SearchColumn != "all" && request.SearchColumn.Length > 3)
            {
            
                var searchParamsName = JsonSerializer.Deserialize<List<TableSearchColoum>>(request.SearchColumn);

                if (searchParamsName.Count != 0)
                    foreach (var searchFilter in from param in searchParamsName
                             where !string.IsNullOrEmpty(param.matchColumn) && !string.IsNullOrEmpty(param.matchValue)
                             let searchColumn = param.matchColumn.ToLower()
                             let searchValue = param.matchValue.Trim()
                             select searchColumn switch
                             {
                                 "global" => filterBuilder.Or(
                                     filterBuilder.Regex("CategoryName", new BsonRegularExpression(searchValue, "i")),
                                     filterBuilder.Regex("IsActive", new BsonRegularExpression(searchValue, "i"))
                                 ),
                                 "categoryName" => filterBuilder.Regex("CategoryName",
                                     new BsonRegularExpression(searchValue, "i")),
                                 "isactive" => filterBuilder.Regex("IsActive",
                                     new BsonRegularExpression(searchValue, "i")),
                                 _ => filters
                             })
                        filters = filterBuilder.And(filters, searchFilter);
            }

            // Construct query for ContactGroupEntity with a left join on itself
            var query = context.DepartmentEntity.AsQueryable()
               
                .Where(x => x.DepartmentId != null);


            // Apply MongoDB filters if any
            if (filters != filterBuilder.Empty)
            {
                var departmentId = await context.DepartmentEntity
                    .Find(filters)
                    .Project(c => c.DepartmentUniqId) // Retrieve ContactGroupId
                    .ToListAsync(cancellationToken);

                // Filter the query based on the retrieved ContactGroupIds
                query = query.Where(x => departmentId.Contains(x.DepartmentUniqId));
            }

            // Get total count before pagination
            var totalCount = query.Count();
            // Apply paging
            var pagedResult = query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var finalResult = pagedResult.Select(x => new TableDepartmentResponse
            {
                DepartmentUniqId = x.DepartmentUniqId,
                DepartmentName = x.DepartmentName,
              

                // Convert IsActive to "Active" or "Deactive"
                IsActive = x.IsActive == 1 ? "Active" : "Deactive"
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
            return new Result<List<TableDepartmentResponse>>(finalResult, paginationInfo, "SUCCESS",
                "Data fetched successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}