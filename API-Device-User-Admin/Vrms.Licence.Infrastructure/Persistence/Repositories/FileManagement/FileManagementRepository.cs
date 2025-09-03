using MongoDB.Driver;
using Vrms.Common.Entity.Identity.FileManager;
using Vrms.Common.Error.Result;
using Vrms.Licence.Domain.DTO_s;
using Vrms.Licence.Domain.Interface;
using Vrms.Licence.Domain.Interface.FileManagement;
using Vrms.Licence.Domain.Models.Request;

namespace Vrms.Licence.Infrastructure.Persistence.Repositories.FileManagement;

public class FileManagementRepository(IIdentityDbContext context):IFileManagementRepository
{
    public async Task<Result> Create(FileEntity fileEntity, IClientSessionHandle session, CancellationToken cancellationToken)
    {
        try
        {
            await context.FileEntity.InsertOneAsync(fileEntity, cancellationToken: cancellationToken);
            var fileDto = new SuccessDtoFile
            {
                FileId = fileEntity.FileGuid,
                FileName = fileEntity.FileName
            };

            return new Result<SuccessDtoFile>(fileDto, "SUCCESS", "File created successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    
    public async Task<Result> Update(FileEntity fileEntity, IClientSessionHandle session, CancellationToken cancellationToken)
    {
        try
        {
            var filter = Builders<FileEntity>.Filter.Eq(f => f.FileGuid, fileEntity.FileGuid);
            var update = Builders<FileEntity>.Update
                .Set(f => f.FileName, fileEntity.FileName)
                .Set(f => f.ApkFileUrl, fileEntity.ApkFileUrl)
                .Set(f => f.ApkDeviceOutputFile, fileEntity.ApkDeviceOutputFile)
                .Set(f => f.ExeFileUrl, fileEntity.ExeFileUrl)
                .Set(f => f.ExeDeviceOutputFile, fileEntity.ExeDeviceOutputFile)
                .Set(f => f.PackageName, fileEntity.PackageName)
                .Set(f => f.ExeName, fileEntity.ExeName)
                .Set(f => f.LastModifiedOn, DateTime.UtcNow); // Optional: Set update timestamp

            var updateResult = await context.FileEntity.UpdateOneAsync(session, filter, update, new UpdateOptions { IsUpsert = false }, cancellationToken);

            if (updateResult.MatchedCount == 0)
            {
                return new Result(ErrorTypeConstant.VALIDATION_ERROR, "High",
                    new List<ResponseDetails> { new() { Code = "EXCEPTION_ERROR", Message ="File not found" } });
            }

            var fileDto = new SuccessDtoFile
            {
                FileId = fileEntity.FileGuid,
                FileName = fileEntity.FileName
            };

            return new Result<SuccessDtoFile>(fileDto, "SUCCESS", "File updated successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    
    public async Task<Result> TableDetail(AppFileRequest request, CancellationToken cancellationToken)
    {
        try
        {
            // Fetch data asynchronously from MongoDB
            var fileDetail = await context.FileEntity
                .Find(x=>x.OrganizationGuid == request.OrganizationId)
                .Project(c => new AppFileResponse
                {
                    FileId = c.FileGuid,
                    FileName = c.FileName,
                    ApkFileUrl = c.ApkFileUrl,
                    ApkDeviceOutputFile = c.ApkDeviceOutputFile,
                    ExeFileUrl = c.ExeFileUrl,
                    ExeDeviceOutputFile = c.ExeDeviceOutputFile,
                    PackageName = c.PackageName,
                    ExeName = c.ExeName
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

            return new Result<List<AppFileResponse>>(pagedResult, paginationInfo, "SUCCESS",
                "Data fetched successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<Result> EditFileDetail(EditFileRequest request, CancellationToken cancellationToken)
    {
        var addressProjection = Builders<FileEntity>.Projection.Expression(c => new
        {
            c.FileName,
            c.FileGuid,
            c.FileStatus,
            c.FileId,
            c.FileSize,
            c.FileType,
            c.ApkFileUrl,
            c.ApkDeviceOutputFile,
            c.PackageName,
            c.ExeFileUrl,
            c.ExeDeviceOutputFile,
            c.ExeName,
        });
        var query = context.FileEntity
            .Find(x => x.FileGuid == request.FileGuid)
            .Project(addressProjection);
        var result = query.FirstOrDefault();


// Manually map the projection result to EditContactAddressRequest
        var editFileResponse = new EditFileResponse
        {
            FileGuid = result.FileGuid,
            FileName = result.FileName,
            FileSize = result.FileSize,
            FileStatus = result.FileStatus,
            FileType = result.FileType,
            ApkFileUrl = result.ApkFileUrl,
            ApkDeviceOutputFile = result.ApkDeviceOutputFile,
            PackageName = result.PackageName,
            ExeName = result.ExeName,
            ExeFileUrl = result.ExeFileUrl,
            ExeDeviceOutputFile = result.ExeDeviceOutputFile,
        };
        return new Result<EditFileResponse>(editFileResponse, "SUCCESS",
            "Contact created successfully");
    }
  
}