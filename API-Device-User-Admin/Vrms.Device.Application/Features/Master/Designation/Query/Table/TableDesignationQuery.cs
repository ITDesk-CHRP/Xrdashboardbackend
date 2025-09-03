using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Device.Application.Interface;
using Vrms.Device.Domain.Interface;
using Vrms.Device.Domain.Interface.master;
using Vrms.Device.Domain.Models.master;

namespace Vrms.Device.Application.Features.Master.Designation.Query.Table;

public class TableDesignationQuery : IRequest<Result>
{
    private string? SearchColumn { get; init; }
    private string? SearchValue { get; init; }
    private string? SortColumn { get; init; }
    private string? SortOrder { get; init; }
    private string? Fields { get; init; }
    private int PageNumber { get; init; } = 1;
    private int PageSize { get; init; } = 10000;

    internal class TableDesignationQueryHandler(
        IDesignationRepository designationRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoDbSessionService mongoDbSessionService,
        ISystemSessionService systemSessionService
    )
        : IRequestHandler<TableDesignationQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public Task<Result> Handle(TableDesignationQuery request, CancellationToken cancellationToken)
        {
            var tableDesignationRequest = new TableDesignationRequest
            {
                SearchColumn = request.SearchColumn,
                SearchValue = request.SearchValue,
                SortColumn = request.SortColumn,
                SortOrder = request.SortOrder,
                Fields = request.Fields,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
            var result =
                designationRepository.TableDetail(tableDesignationRequest, cancellationToken);
            return result;
        }
    }
}