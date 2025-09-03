using AutoMapper;
using FluentValidation;
using MediatR;
using Vrms.Common.Entity.Event;
using Vrms.Common.Error.Result;
using Vrms.Common.Helper.Helper;
using Vrms.Device.Application.Features.Event.Commands.Create;
using Vrms.Device.Application.Interface;
using Vrms.Device.Domain.Interface;
using Vrms.Device.Domain.Interface.Event;

namespace Vrms.Device.Application.Features.Event.Commands.Start;

public class StartEventCommands : IRequest<Result>
{
  public string? EventLogUniqId { get; set; }
    public string? EventUniqId { get; set; }
    public DateTime? EventStartDateTime { get; set; }
    public DateTime? EventEndDateTime { get; set; }
    public string? TrainerUniqId { get; set; }
    public string? CreatedBy { get; set; }
    public string? SessionId { get; set; }

    internal class StartEventCommandsHandler(
        IEventRepository eventRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoDbSessionService mongoDbSessionService,
        ISystemSessionService systemSessionService,
        IValidator<CreateEventCommands> validator)
        : IRequestHandler<StartEventCommands, Result>
    {
        private readonly ErrorHelper _errorHelper = new();

        public async Task<Result> Handle(StartEventCommands request, CancellationToken cancellationToken)
        {
            // var validationResult = await validator.ValidateAsync(request, cancellationToken);
            // if (!validationResult.IsValid)
            //     return Result.Failure(
            //         validationResult.Errors.Select(e => e.xErrorMessage)
            //     );

            using var session = await mongoDbSessionService.StartDatabaseSession(cancellationToken);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_EMPLOYEE");
            var systemSessionDetails = await systemSessionService.ValidateSessionAsync(
                request.CreatedBy, request.SessionId, cancellationToken);

            if (systemSessionDetails == null)
                return _errorHelper.CreateErrorResult("SESSION_EXPIRE", "Request cannot be null");
            try
            {
               
              
                session.StartTransaction();
                request.CreatedBy = systemSessionDetails.UserId;
                request.SessionId = systemSessionDetails.SessionId;
                EventLogEntity eventLogEntity = new EventLogEntity
                {
                    EventLogUniqId = request.EventLogUniqId,
                    EventUniqId = request.EventUniqId,
                    TrainerUniqId= request.TrainerUniqId,
                    EventStartDateTime = request.EventStartDateTime,
                    EventEndDateTime= request.EventEndDateTime,
                    CreatedBy = request.CreatedBy,
                    CreatedOn = DateTime.UtcNow,
                    SessionId = request.SessionId,
                };
                //var department = mapper.Map<DepartmentEntity>(request);
                var result = await eventRepository.StartEventAsync(eventLogEntity, session, cancellationToken);

                if (!result.IsSuccess)
                {
                    await session.AbortTransactionAsync(cancellationToken);
                    return result;
                }

                await session.CommitTransactionAsync(cancellationToken);
                childSpan?.Finish(SpanStatus.Ok);
                return result;
            }
            catch (Exception ex)
            {
                await session.AbortTransactionAsync(cancellationToken);
                childSpan?.Finish(ex);
                return _errorHelper.CreateErrorResult("EXCEPTION", ex.Message);
            }
        }
    }
}