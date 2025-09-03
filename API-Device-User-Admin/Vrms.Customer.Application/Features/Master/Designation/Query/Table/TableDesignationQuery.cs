using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Customer.Application.Interface;
using Vrms.Customer.Domain.Interface;
using Vrms.Customer.Domain.Interface.master;
using Vrms.Customer.Domain.Models.master;

namespace Vrms.Customer.Application.Features.Master.Designation.Query.Table;

public class TableDesignationQuery : IRequest<Result>
{
    public string? SearchColumn { get; init; }
    public string? SearchValue { get; init; }
    public string? SortColumn { get; init; }
    public string? SortOrder { get; init; }
    public string? Fields { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;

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