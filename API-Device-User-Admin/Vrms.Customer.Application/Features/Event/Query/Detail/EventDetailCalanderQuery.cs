using AutoMapper;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Customer.Application.Interface;
using Vrms.Customer.Domain.Interface;
using Vrms.Customer.Domain.Interface.Event;
using Vrms.Customer.Domain.Interface.master;
using Vrms.Customer.Domain.Models.master;

namespace Vrms.Customer.Application.Features.Event.Query.Detail;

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