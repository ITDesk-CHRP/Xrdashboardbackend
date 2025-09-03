using AutoMapper;
using FluentValidation;
using MediatR;
using Vrms.Common.Entity.Master;
using Vrms.Common.Error.Result;
using Vrms.Common.Helper.Helper;
using Vrms.Customer.Application.Interface;
using Vrms.Customer.Domain.Interface;
using Vrms.Customer.Domain.Interface.master;

namespace Vrms.Customer.Application.Features.Master.Designation.Commands.Create;

public class CreateDesignationCommands : IRequest<Result>
{
  
    public required string DesignationName { get; set; }
   
    public string? CreatedBy { get; set; }
    public string? SessionId { get; set; }

    internal class CreateDesignationCommandsHandler(
        IDesignationRepository designationRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoDbSessionService mongoDbSessionService,
        ISystemSessionService systemSessionService,
        IValidator<CreateDesignationCommands> validator)
        : IRequestHandler<CreateDesignationCommands, Result>
    {
        private readonly ErrorHelper _errorHelper = new();

        public async Task<Result> Handle(CreateDesignationCommands request, CancellationToken cancellationToken)
        {
            // var validationResult = await validator.ValidateAsync(request, cancellationToken);
            // if (!validationResult.IsValid)
            //     return Result.Failure(
            //         validationResult.Errors.Select(e => e.ErrorMessage)
            //     );

            var systemSessionDetails = await systemSessionService.ValidateSessionAsync(
                request.CreatedBy, request.SessionId, cancellationToken);

            if (systemSessionDetails == null)
                return _errorHelper.CreateErrorResult("SESSION_EXPIRE", "Request cannot be null");
            using var session = await mongoDbSessionService.StartDatabaseSession(cancellationToken);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_DESIGNATION");

            try
            {
                session.StartTransaction();
                request.CreatedBy = systemSessionDetails.UserId;
                request.SessionId = systemSessionDetails.SessionId;
                DesignationEntity designationEntity = new DesignationEntity
                {
                    DesignationUniqId = Guid.NewGuid().ToString(),
                    DesignationName = request.DesignationName,
                    CreatedBy = systemSessionDetails.UserId,
                    SessionId = request.SessionId,
                };
                var result = await designationRepository.CreateAsync(designationEntity, session, cancellationToken);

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