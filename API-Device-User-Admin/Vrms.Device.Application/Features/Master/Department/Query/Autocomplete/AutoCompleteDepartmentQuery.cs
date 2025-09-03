using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Device.Application.Interface;
using Vrms.Device.Domain.Interface;
using Vrms.Device.Domain.Interface.master;
using Vrms.Device.Domain.Models.master;

namespace Vrms.Device.Application.Features.Master.Department.Query.Autocomplete;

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