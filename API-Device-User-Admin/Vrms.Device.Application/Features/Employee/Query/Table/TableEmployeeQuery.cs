using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Device.Application.Interface;
using Vrms.Device.Domain.Interface;
using Vrms.Device.Domain.Interface.Employee;
using Vrms.Device.Domain.Models.master;

namespace Vrms.Device.Application.Features.Employee.Query.Table;

public class TableEmployeeQuery : IRequest<Result>
{
    private string? SearchColumn { get; init; }
    private string? SearchValue { get; init; }
    private string? SortColumn { get; init; }
    private string? SortOrder { get; init; }
    private string? Fields { get; init; }
    private int PageNumber { get; init; } = 1;
    private int PageSize { get; init; } = 100000;
    private string? SystemUserType { get; init; } = "EMPLOYEE";

    internal class TableEmployeeQueryHandler(
        IEmployeeRepository employeeRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoDbSessionService mongoDbSessionService,
        ISystemSessionService systemSessionService
    )
        : IRequestHandler<TableEmployeeQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public Task<Result> Handle(TableEmployeeQuery request, CancellationToken cancellationToken)
        {
            var tableEmployeeRequest = new TableEmployeeRequest()
            {
                SearchValue = request.SearchValue,
                SearchColumn = request.SearchColumn,
                SortColumn = request.SortColumn,
                SortOrder = request.SortOrder,
                Fields = request.Fields,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                SystemUserType = request.SystemUserType,
            };
            var result =
                employeeRepository.TableDetail(tableEmployeeRequest, cancellationToken);
            return result;
        }
    }
}