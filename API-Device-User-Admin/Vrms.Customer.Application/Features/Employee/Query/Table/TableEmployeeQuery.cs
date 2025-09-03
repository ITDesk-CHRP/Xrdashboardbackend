using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Customer.Application.Interface;
using Vrms.Customer.Domain.Interface;
using Vrms.Customer.Domain.Interface.Employee;
using Vrms.Customer.Domain.Interface.master;
using Vrms.Customer.Domain.Models.master;

namespace Vrms.Customer.Application.Features.Employee.Query.Table;

public class TableEmployeeQuery : IRequest<Result>
{
    public string? SearchColumn { get; init; }
    public string? SearchValue { get; init; }
    public string? SortColumn { get; init; }
    public string? SortOrder { get; init; }
    public string? Fields { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? SystemUserType { get; init; }
    public string? DepartmentId { get; set; }
    public string? DesignationId { get; set; }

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
                DepartmentId = request.DepartmentId,
                DesignationId = request.DesignationId,
            };
            var result =
                employeeRepository.TableDetail(tableEmployeeRequest, cancellationToken);
            return result;
        }
    }
}