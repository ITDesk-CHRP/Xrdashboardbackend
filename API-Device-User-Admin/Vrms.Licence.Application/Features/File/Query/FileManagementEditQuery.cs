using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Licence.Application.Features.Organization.Query;
using Vrms.Licence.Domain.Interface;
using Vrms.Licence.Domain.Interface.FileManagement;
using Vrms.Licence.Domain.Interface.Organization;
using Vrms.Licence.Domain.Models.Request;

namespace Vrms.Licence.Application.Features.File.Query;

public class FileManagementEditQuery : IRequest<Result>
{
    public string? FileGuid { get; init; }="all";
 

    internal class FileManagementEditQueryHandler(
        IFileManagementRepository fileManagementRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoIdentityDbSessionService mongoDbSessionService
    )
        : IRequestHandler<FileManagementEditQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public async Task<Result> Handle(FileManagementEditQuery request, CancellationToken cancellationToken)
        {
            var editFileRequest = new EditFileRequest()
            {
                FileGuid = request.FileGuid,
              
            };
            var result = fileManagementRepository.EditFileDetail(editFileRequest, cancellationToken);
            return await result;
        }
    }
}