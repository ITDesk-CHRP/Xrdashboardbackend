using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Device.Application.Interface;
using Vrms.Device.Domain.Interface;
using Vrms.Device.Domain.Interface.DataSync;
using Vrms.Device.Domain.Interface.System;

namespace Vrms.Device.Application.Features.System.Query;

public class AppConfigQuery : IRequest<Result>
{
   

    internal class AppConfigQueryHandler(
        IAppConfigRepository appConfigRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoDbSessionService mongoDbSessionService,
        ISystemSessionService systemSessionService
    )
        : IRequestHandler<AppConfigQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public Task<Result> Handle(AppConfigQuery request, CancellationToken cancellationToken)
        {
           
            var result =
                appConfigRepository.GetAppConfigAsync( cancellationToken);
            return result;
        }
    }
}