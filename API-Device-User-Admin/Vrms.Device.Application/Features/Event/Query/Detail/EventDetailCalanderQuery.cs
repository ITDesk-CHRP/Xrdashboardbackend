using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Device.Application.Interface;
using Vrms.Device.Domain.Interface;
using Vrms.Device.Domain.Interface.Event;

namespace Vrms.Device.Application.Features.Event.Query.Detail;

public class EventDetailCalanderQuery : IRequest<Result>
{
   

    internal class EventDetailCalanderQueryHandler(
        IEventRepository eventRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoDbSessionService mongoDbSessionService,
        ISystemSessionService systemSessionService
    )
        : IRequestHandler<EventDetailCalanderQuery, Result>
    {
        private readonly IMapper _mapper = mapper;

        public Task<Result> Handle(EventDetailCalanderQuery request, CancellationToken cancellationToken)
        {
          
            var result =
                eventRepository.EventDetailCalander( cancellationToken);
            return result;
        }
    }
}