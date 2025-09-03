using AutoMapper;
using MediatR;
using Vrms.Customer.Application.Interface;
using Vrms.Customer.Domain.Interface;
using Vrms.Customer.Domain.Interface.master;
using Vrms.Customer.Domain.Models.master;

namespace Vrms.Customer.Application.Features.ResultDetail.Query.Autocomplete;

public class AutoCompleteDepartmentQuery : IRequest<Result>
{
    public string? DepartmentName { get; init; } = "";

    internal class AutoCompleteDepartmentQueryHandler(
        IDepartmentRepository departmentRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoDbSessionService mongoDbSessionService,
        ISystemSessionService systemSessionService
    )
        : IRequestHandler<AutoCompleteDepartmentQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public Task<Result> Handle(AutoCompleteDepartmentQuery request, CancellationToken cancellationToken)
        {
            var autoCompleteDepartmentRequest = mapper.Map<AutoCompleteDepartmentRequest>(request);
            var result =
                departmentRepository.Autocomplete(autoCompleteDepartmentRequest, cancellationToken);
            return result;
        }
    }
}