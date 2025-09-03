using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Customer.Application.Features.Employee.Query.Edit;
using Vrms.Customer.Application.Interface;
using Vrms.Customer.Domain.Interface;
using Vrms.Customer.Domain.Interface.Employee;
using Vrms.Customer.Domain.Interface.ResultDetail;
using Vrms.Customer.Domain.Models.master;
using Vrms.Customer.Domain.Models.ResultDetail;

namespace Vrms.Customer.Application.Features.ResultDetail.Query.ResultDetail;

public class ResultDetailQuery : IRequest<Result>
{
    public  string? EmployeeUniqId { get; set; } 

    internal class ResultDetailQueryHandler(
        IResultRepository resultRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoDbSessionService mongoDbSessionService,
        ISystemSessionService systemSessionService
    )
        : IRequestHandler<ResultDetailQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public Task<Result> Handle(ResultDetailQuery request, CancellationToken cancellationToken)
        {
            var resultRequest = mapper.Map<ResultRequest>(request);
            var result =
                resultRepository.ResultDetail(resultRequest, cancellationToken);
            return result;
        }
    }
}