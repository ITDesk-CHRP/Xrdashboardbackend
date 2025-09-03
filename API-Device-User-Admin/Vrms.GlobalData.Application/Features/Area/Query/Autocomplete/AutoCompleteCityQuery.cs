using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.GlobalData.Domain.Interface.Area.PanNo;
using Vrms.GlobalData.Domain.Models.Area;

namespace Vrms.GlobalData.Application.Features.Area.Query.Autocomplete;

public class AutoCompleteCityQuery : IRequest<Result>
{
    public string? StateName { get; init; } = "";

    internal class AutoCompleteCityQueryHandler(
        IPincodeRepository pincodeRepository,
        IMapper mapper,
        IHub sentryHub
    )
        : IRequestHandler<AutoCompleteCityQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public async Task<Result> Handle(AutoCompleteCityQuery request, CancellationToken cancellationToken)
        {
            var autoCompleteCityRequest = mapper.Map<AutoCompleteCityRequest>(request);
            var result = await pincodeRepository.AutocompleteCity(autoCompleteCityRequest, cancellationToken);
            return result;
        }
    }
}