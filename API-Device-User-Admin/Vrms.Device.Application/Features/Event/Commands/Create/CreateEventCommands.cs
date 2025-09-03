using AutoMapper;
using FluentValidation;
using MediatR;
using Vrms.Common.Entity.Event;
using Vrms.Common.Error.Result;
using Vrms.Common.Helper.Helper;
using Vrms.Device.Application.Interface;
using Vrms.Device.Domain.Interface;
using Vrms.Device.Domain.Interface.Event;

namespace Vrms.Device.Application.Features.Event.Commands.Create;

public class CreateEventCommands : IRequest<Result>
{
    public string? EventUniqId { get; set; }
    public string? EventTitle { get; set; }
    public string? EventDescription { get; set; }
    public DateTime? EventStartDate { get; set; }
    public DateTime? EventEndDate { get; set; }
    public string? EventLocation { get; set; }
    public string? DepartmentUniqId { get; set; }
    public string? DesignationUniqId { get; set; }
    public bool? IsOnlineMeeting { get; set; }
    public string? EventAddress { get; set; }
    private string? CreatedBy { get; set; }
    private string? SessionId { get; set; }
    public List<EventModule>? EventModule { get; set; }

    internal class CreateEventCommandsHandler(
        IEventRepository eventRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoDbSessionService mongoDbSessionService,
        ISystemSessionService systemSessionService,
        IValidator<CreateEventCommands> validator)
        : IRequestHandler<CreateEventCommands, Result>
    {
        private readonly ErrorHelper _errorHelper = new();

        public async Task<Result> Handle(CreateEventCommands request, CancellationToken cancellationToken)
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
                EventEntity eventEntity = new EventEntity
                {
                    EventUniqId = request.EventUniqId,
                    EventTitle = request.EventTitle,
                    EventDescription= request.EventDescription,
                    EventStartDate = request.EventStartDate,
                    EventEndDate= request.EventEndDate,
                    DepartmentUniqId= request.DepartmentUniqId,
                    DesignationUniqId= request.DesignationUniqId,
                    CreatedBy = request.CreatedBy,
                    CreatedOn = DateTime.UtcNow,
                    SessionId = request.SessionId,
                    IsOnlineMeeting= request.IsOnlineMeeting,
                    EventLocation= request.EventLocation,
                    EventAddress=request.EventAddress,
                    EventModule=request.EventModule,
                };
                //var department = mapper.Map<DepartmentEntity>(request);
                var result = await eventRepository.CreateAsync(eventEntity, session, cancellationToken);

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