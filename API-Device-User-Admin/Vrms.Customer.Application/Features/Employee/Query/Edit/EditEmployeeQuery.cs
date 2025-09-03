using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Customer.Application.Interface;
using Vrms.Customer.Domain.Interface;
using Vrms.Customer.Domain.Interface.Employee;
using Vrms.Customer.Domain.Interface.master;
using Vrms.Customer.Domain.Models.master;

namespace Vrms.Customer.Application.Features.Employee.Query.Edit;

public class EditEmployeeQuery : IRequest<Result>
{
    public  string? EmployeeGuid { get; set; } 

    internal class EditEmployeeQueryHandler(
        IEmployeeRepository employeeRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoDbSessionService mongoDbSessionService,
        ISystemSessionService systemSessionService
    )
        : IRequestHandler<EditEmployeeQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public Task<Result> Handle(EditEmployeeQuery request, CancellationToken cancellationToken)
        {
            var editEmployeeRequest = mapper.Map<EditEmployeeRequest>(request);
            var result =
                employeeRepository.EditDetail(editEmployeeRequest, cancellationToken);
            return result;
        }
    }
}