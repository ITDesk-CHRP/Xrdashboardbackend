using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Device.Application.Interface;
using Vrms.Device.Domain.Interface;
using Vrms.Device.Domain.Interface.master;
using Vrms.Device.Domain.Models.master;

namespace Vrms.Device.Application.Features.Master.Department.Query.Table;

public class TableDepartmentQuery : IRequest<Result>
{
    private string? SearchColumn { get; init; }
    private string? SearchValue { get; init; }
    private string? SortColumn { get; init; }
    private string? SortOrder { get; init; }
    private string? Fields { get; init; }
    private int PageNumber { get; init; } = 1;
    private int PageSize { get; init; } = 10000;

    internal class TableDepartmentQueryHandler(
        IDepartmentRepository departmentRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoDbSessionService mongoDbSessionService,
        ISystemSessionService systemSessionService
    )
        : IRequestHandler<TableDepartmentQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public Task<Result> Handle(TableDepartmentQuery request, CancellationToken cancellationToken)
        {
            var tableDepartmentRequest = new TableDepartmentRequest
            {
                SearchValue = request.SearchValue,
                SearchColumn = request.SearchColumn,
                SortColumn = request.SortColumn,
                SortOrder = request.SortOrder,
                Fields = request.Fields,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
            var result =
                departmentRepository.TableDetail(tableDepartmentRequest, cancellationToken);
            return result;
        }
    }
}