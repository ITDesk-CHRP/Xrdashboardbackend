using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.GlobalData.Domain.Interface.Area.PanNo;
using Vrms.GlobalData.Domain.Models.Area;

namespace Vrms.GlobalData.Application.Features.Area.Query.Autocomplete;

public class AutoCompletePincodeQuery : IRequest<Result>
{
    public string? PinCode { get; init; } = "";

    internal class AutoCompletePincodeQueryHandler(
        IPincodeRepository pincodeRepository,
        IMapper mapper,
        IHub sentryHub
    )
        : IRequestHandler<AutoCompletePincodeQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public async Task<Result> Handle(AutoCompletePincodeQuery request, CancellationToken cancellationToken)
        {
            var autoCompleteBrandRequest = mapper.Map<AutoCompleteGlobalPincodeRequest>(request);
            var result = await pincodeRepository.Autocomplete(autoCompleteBrandRequest, cancellationToken);
            return result;
        }
    }
}