using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Device.Application.Interface;
using Vrms.Device.Domain.Interface;
using Vrms.Device.Domain.Interface.master;
using Vrms.Device.Domain.Models.master;

namespace Vrms.Device.Application.Features.Master.Designation.Query.Autocomplete;

public class AutoCompleteDesignationQuery : IRequest<Result>
{
    public string? DesignationName { get; init; } = "";

    internal class AutoCompleteDesignationQueryHandler(
        IDesignationRepository designationRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoDbSessionService mongoDbSessionService,
        ISystemSessionService systemSessionService
    )
        : IRequestHandler<AutoCompleteDesignationQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public Task<Result> Handle(AutoCompleteDesignationQuery request, CancellationToken cancellationToken)
        {
            var autoCompleteDesignationRequest = mapper.Map<AutoCompleteDesignationRequest>(request);
            var result =
                designationRepository.Autocomplete(autoCompleteDesignationRequest, cancellationToken);
            return result;
        }
    }
}