using AutoMapper;
using MediatR;
using Vrms.Common.Entity.Identity.FileManager;
using Vrms.Common.Error.Result;
using Vrms.Licence.Application.Interface;
using Vrms.Licence.Domain.Interface;
using Vrms.Licence.Domain.Interface.FileManagement;
using Vrms.Licence.Domain.Interface.Organization;
using Vrms.Licence.Domain.Models.Request;

namespace Vrms.Licence.Application.Features.File.Commands;

public class FileUpdateRequestCommands : IRequest<Result>
{
     public string? FileGuid { get; set; }
     public string? OrganizationGuid { get; set; }
     public string? ProductGuid { get; set; }
     public string? FileName { get; set; }
     public string? ApkFileUrl { get; set; }
     public string? ApkDeviceOutputFile { get; set; }
     public string? ExeFileUrl { get; set; }
     public string? ExeDeviceOutputFile { get; set; }
     public string? FileStatus { get; set; }
     public string? FileType { get; set; }
     public string? FileSize { get; set; }
     public string? SessionId { get; set; }
     public string? ExeName { get; set; }
     public string? PackageName { get; set; }
     public DateTime? CreatedOn { get; set; } = DateTime.Now;
     public DateTime? LastActivityDateTime { get; set; } = DateTime.Now;
   

    internal class FileUpdateRequestCommandsHandler(
        IFileManagementRepository fileManagementRepository,
        IPasswordService passwordService,
        IMapper mapper,
        IHub sentryHub,
        IMongoIdentityDbSessionService mongoDbSessionService)
        : IRequestHandler<FileUpdateRequestCommands, Result>
    {
        private readonly IHub _sentryHub = sentryHub ?? throw new ArgumentNullException(nameof(sentryHub));

        public async Task<Result> Handle(FileUpdateRequestCommands request,
            CancellationToken cancellationToken)
        {
            if (request == null)
                return new Result<string>("INVALID_REQUEST", "ERROR",
                    [new ResponseDetails { Code = "INVALID_REQUEST", Message = "Request cannot be null" }]);

            var session = await mongoDbSessionService.StartDatabaseSession(cancellationToken);
            var childSpan = _sentryHub.GetSpan()?.StartChild("CREATE_CONTACT_CATEGORY");

            try
            {
              //  request.FileGuid = Guid.NewGuid().ToString();
                FileEntity fileEntity = new FileEntity()
                {
                    FileGuid = request.FileGuid,
                    OrganizationGuid = request.OrganizationGuid,
                   // ProductGuid = request.ProductGuid,
                    FileName = request.FileName,
                    ApkFileUrl = request.ApkFileUrl,
                    ApkDeviceOutputFile = request.ApkDeviceOutputFile,
                    ExeFileUrl = request.ExeFileUrl,
                    ExeDeviceOutputFile = request.ExeDeviceOutputFile,
                    FileStatus = request.FileStatus,
                    FileType = request.FileType,
                    FileSize = request.FileSize,
                    SessionId = request.SessionId,
                    ExeName = request.ExeName,
                    PackageName = request.PackageName
                };
                //var organizationRequest = mapper.Map<FileEntity>(request);
                var result =
                    await fileManagementRepository.Update(fileEntity, session,
                        cancellationToken);

                if (result == null) await session.AbortTransactionAsync(cancellationToken);

                await session.CommitTransactionAsync(cancellationToken);
                return result;
            }
            catch (Exception ex)
            {
                await session.AbortTransactionAsync(cancellationToken);
                childSpan?.Finish(ex);
                return new Result(ErrorTypeConstant.VALIDATION_ERROR, "High",
                    new List<ResponseDetails> { new() { Code = "EXCEPTION_ERROR", Message = ex.Message } });
            }
        }
    }
}