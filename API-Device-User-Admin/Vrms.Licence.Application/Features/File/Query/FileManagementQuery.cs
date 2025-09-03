using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Licence.Application.Features.Organization.Query;
using Vrms.Licence.Domain.Interface;
using Vrms.Licence.Domain.Interface.FileManagement;
using Vrms.Licence.Domain.Interface.Organization;
using Vrms.Licence.Domain.Models.Request;

namespace Vrms.Licence.Application.Features.File.Query;

public class FileManagementQuery : IRequest<Result>
{
    private string? SearchColumn { get; init; }="all";
    private string? SearchValue { get; init; }
    private string? SortColumn { get; init; }
    private string? SortOrder { get; init; }
    private string? Fields { get; init; }
    private int PageNumber { get; init; } = 1;
    private int PageSize { get; init; } = 10;
    public string? OrganizationId { get; init; }

    internal class FileManagementQueryHandler(
        IFileManagementRepository fileManagementRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoIdentityDbSessionService mongoDbSessionService
    )
        : IRequestHandler<FileManagementQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public async Task<Result> Handle(FileManagementQuery request, CancellationToken cancellationToken)
        {
            var tableOrganizationRequest = new AppFileRequest()
            {
                SearchColumn = request.SearchColumn,
                SearchValue = request.SearchValue,
                SortColumn = request.SortColumn,
                SortOrder = request.SortOrder,
                Fields = request.Fields,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                OrganizationId = request.OrganizationId
            };
            var result = fileManagementRepository.TableDetail(tableOrganizationRequest, cancellationToken);
            return await result;
        }
    }
}