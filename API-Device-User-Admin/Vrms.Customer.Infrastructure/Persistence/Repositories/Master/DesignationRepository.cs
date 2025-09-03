using MongoDB.Bson;
using MongoDB.Driver;
using Newtonsoft.Json;
using Vrms.Common.Entity.DataSync;
using Vrms.Common.Entity.Master;
using Vrms.Common.Error.Result;
using Vrms.Common.Models.Common;
using Vrms.Customer.Domain.DTO_s.Master.Designation;
using Vrms.Customer.Domain.Interface;
using Vrms.Customer.Domain.Interface.master;
using Vrms.Customer.Domain.Models.master;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace Vrms.Customer.Infrastructure.Persistence.Repositories.Master;

public class DesignationRepository(ICustomerDbContext context) : IDesignationRepository
{
    public async Task<Result> CreateAsync(DesignationEntity request,
        IClientSessionHandle session,
        CancellationToken cancellationToken)
    {
        var existingCategory = await context.DesignationEntity
            .Find(x => x.DesignationName == request.DesignationName)
            .SingleOrDefaultAsync(cancellationToken);
        if (existingCategory != null)
            return new Result(
                ErrorTypeConstant.VALIDATION_ERROR,
                "WARNING",
                [
                    new ResponseDetails
                        { Code = ErrorTypeConstant.VALIDATION_ERROR, Message = "Designation already exists" }
                ]
            );
        await context.DesignationEntity.InsertOneAsync(request, cancellationToken: cancellationToken);
        DataSyncEntity dataSyncEntity = new DataSyncEntity
        {
            SyncUniqId = request.DesignationUniqId,
            SyncMode = "ONLINE",
            SyncTableName = "DesignationMaster",
            SyncData = JsonConvert.SerializeObject(request, Formatting.Indented),
            SyncStatus = "PENDING",
            SyncRequest = DateTime.Now,
            SyncType = "INSERT"
        };
        await context.DataSyncEntity.InsertOneAsync(dataSyncEntity, cancellationToken: cancellationToken);
        var typeDto = new SucessDtoDesignation
        {
            DesignationUniqId = request.DesignationUniqId,
            DesignationName = request.DesignationName
        };

        return new Result<SucessDtoDesignation>(typeDto, "SUCCESS", "Designation created successfully");
    }

    public Task<Result> Autocomplete(AutoCompleteDesignationRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var designstionsQueary = context.DesignationEntity.AsQueryable()
                // .Where(x => x.IsDeleted == 0)
                .Where(x => string.IsNullOrEmpty(request.DesignationName) ||
                            x.DesignationName.ToLower().Contains(request.DesignationName.ToLower()))
                .Select(x => new AutocompleteDtoDesignstion
                {
                    DesignationUniqId = x.DesignationUniqId,
                    DesignationName = x.DesignationName
                })
                .ToList();
            // Return the result as a success response
            return Task.FromResult<Result>(new Result<List<AutocompleteDtoDesignstion>>(designstionsQueary,
                "SUCCESS",
                "Designation created successfully"));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<Result> UpdateAsync(UpdateDesignationRequest request, IClientSessionHandle session,
        CancellationToken cancellationToken)
    {
        try
        {
            // var existingDepartment = await context.DesignationEntity
            //     .Find(x => x.DesignationName == request.DesignationName &&
            //                x.DesignationId != request.DesignationId)
            //     .SingleOrDefaultAsync(cancellationToken);
            // if (existingDepartment != null)
            //     return new Result(
            //         ErrorTypeConstant.VALIDATION_ERROR,
            //         "WARNING",
            //         [
            //             new ResponseDetails
            //                 { Code = ErrorTypeConstant.VALIDATION_ERROR, Message = "Business Type already exists" }
            //         ]
            //     );
            var filter =
                Builders<DesignationEntity>.Filter.Eq(x => x.DesignationUniqId,
                    request.DesignationUniqId);
            var oldCategory = await context.DesignationEntity.Find(filter)
                .FirstOrDefaultAsync(cancellationToken);
            if (oldCategory == null)
                return new Result(
                    ErrorTypeConstant.VALIDATION_ERROR,
                    "WARNING",
                    [new ResponseDetails { Code = ErrorTypeConstant.VALIDATION_ERROR, Message = "Trade Not Found" }]
                );
            var update = Builders<DesignationEntity>.Update
                .Set(x => x.DesignationName, request.DesignationName)
                .Set(x => x.IsActive, request.IsActive)
                .Set(x => x.LastModifiedBy, request.ModifiedBy)
                .Set(x => x.SessionId, request.SessionId);
            await context.DesignationEntity.UpdateOneAsync( filter, update,
                cancellationToken: cancellationToken);
            DataSyncEntity dataSyncEntity = new DataSyncEntity
            {
                SyncMode = "ONLINE",
                SyncTableName = "DesignationMaster",
                SyncData = JsonConvert.SerializeObject(request, Formatting.Indented),
                SyncStatus = "PENDING",
                SyncRequest = DateTime.Now,
                SyncType = "UPDATE"
            };
            await context.DataSyncEntity.InsertOneAsync(dataSyncEntity, cancellationToken: cancellationToken);
            var departmentDto = new SucessDtoDesignation
            {
                DesignationUniqId = request.DesignationUniqId,
                DesignationName = request.DesignationName
            };
            return new Result<SucessDtoDesignation>(departmentDto, "SUCCESS", "Type update successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<Result> DeleteAsync(DeleteDesignationRequest request, IClientSessionHandle session,
        CancellationToken cancellationToken)
    {
        try
        {
           
            var deleteFilter =
                Builders<DesignationEntity>.Filter.Eq(x => x.DesignationUniqId,
                    request.DesignationUniqId);
            if (deleteFilter == null)
                return new Result(
                    ErrorTypeConstant.VALIDATION_ERROR,
                    "WARNING",
                    [new ResponseDetails { Code = ErrorTypeConstant.VALIDATION_ERROR, Message = "Trade Not Found" }]
                );
            var deleteResult = context.DesignationEntity
                .DeleteOne(session, deleteFilter, cancellationToken: cancellationToken);
            var departmentDto = new SucessDtoDesignation
            {
                DesignationUniqId = request.DesignationUniqId,
                DesignationName = ""
            };
            return new Result<SucessDtoDesignation>(departmentDto, "SUCCESS", "Trade deleted successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<Result> TableDetail(TableDesignationRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var filterBuilder = Builders<DesignationEntity>.Filter;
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
            var query = context.DesignationEntity.AsQueryable()
                
                .Where(x => x.DesignationId != null);


            // Apply MongoDB filters if any
            if (filters != filterBuilder.Empty)
            {
                var departmentId = await context.DesignationEntity
                    .Find(filters)
                    .Project(c => c.DesignationId) // Retrieve ContactGroupId
                    .ToListAsync(cancellationToken);

                // Filter the query based on the retrieved ContactGroupIds
                query = query.Where(x => departmentId.Contains(x.DesignationId));
            }

            // Get total count before pagination
            var totalCount = query.Count();
            // Apply paging
            var pagedResult = query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var finalResult = pagedResult.Select(x => new TableDesignationResponse
            {
                DesignationUniqId = x.DesignationUniqId,
                DesignationName = x.DesignationName,
              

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
            return new Result<List<TableDesignationResponse>>(finalResult, paginationInfo, "SUCCESS",
                "Data fetched successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}