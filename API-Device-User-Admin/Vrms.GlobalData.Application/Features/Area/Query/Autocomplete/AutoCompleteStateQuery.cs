using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.GlobalData.Domain.Interface.Area.PanNo;
using Vrms.GlobalData.Domain.Models.Area;

namespace Vrms.GlobalData.Application.Features.Area.Query.Autocomplete;

public class AutoCompleteStateQuery : IRequest<Result>
{
   

    internal class AutoCompleteStateQueryHandler(
        IPincodeRepository pincodeRepository,
        IMapper mapper,
        IHub sentryHub
    )
        : IRequestHandler<AutoCompleteStateQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public async Task<Result> Handle(AutoCompleteStateQuery request, CancellationToken cancellationToken)
        {
           
            var result = await pincodeRepository.AutocompleteState( cancellationToken);
            return result;
        }
    }
}