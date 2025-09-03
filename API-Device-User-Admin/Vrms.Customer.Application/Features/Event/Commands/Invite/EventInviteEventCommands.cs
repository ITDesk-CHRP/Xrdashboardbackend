using AutoMapper;
using FluentValidation;
using MediatR;
using Vrms.Common.Entity.Event;
using Vrms.Common.Error.Result;
using Vrms.Common.Helper.Helper;
using Vrms.Customer.Application.Interface;
using Vrms.Customer.Domain.Interface;
using Vrms.Customer.Domain.Interface.Event;

namespace Vrms.Customer.Application.Features.Event.Commands.Invite;

public class EventInviteEventCommands : IRequest<Result>
{
    public IEnumerable<EventInviteEntity>? eventInvite { get; set; }
    private string? CreatedBy { get; set; }
    private string? SessionId { get; set; }

    internal class EventInviteEventCommandsHandler(
        IEventRepository eventRepository,
        IMapper mapper,
        IHub sentryHub,
        IPasswordService passwordService,
        IMongoDbSessionService mongoDbSessionService,
        ISystemSessionService systemSessionService,
        IValidator<EventInviteEventCommands> validator)
        : IRequestHandler<EventInviteEventCommands, Result>
    {
        private readonly ErrorHelper _errorHelper = new();

        public async Task<Result> Handle(EventInviteEventCommands request, CancellationToken cancellationToken)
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
                foreach (var invite in request.eventInvite ?? Enumerable.Empty<EventInviteEntity>())
                {
                    invite.InviteUniqId = Guid.NewGuid().ToString();
                    invite.CreatedBy = systemSessionDetails.UserId;
                    invite.SessionId = systemSessionDetails.SessionId;
                }

               
                //var department = mapper.Map<DepartmentEntity>(request);
                var result = await eventRepository.InviteAsync(request.eventInvite, session, cancellationToken);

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