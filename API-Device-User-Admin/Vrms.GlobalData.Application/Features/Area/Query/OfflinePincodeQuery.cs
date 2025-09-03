using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.GlobalData.Application.Features.Area.Query.Autocomplete;
using Vrms.GlobalData.Domain.Interface.Area.PanNo;
using Vrms.GlobalData.Domain.Models.Area;

namespace Vrms.GlobalData.Application.Features.Area.Query;

public class OfflinePincodeQuery : IRequest<Result>
{
   

    internal class OfflinePincodeQueryHandler(
        IPincodeRepository pincodeRepository,
        IMapper mapper,
        IHub sentryHub
    )
        : IRequestHandler<OfflinePincodeQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public async Task<Result> Handle(OfflinePincodeQuery request, CancellationToken cancellationToken)
        {
            
            var result = await pincodeRepository.OfflinePincode( cancellationToken);
            return result;
        }
    }
}