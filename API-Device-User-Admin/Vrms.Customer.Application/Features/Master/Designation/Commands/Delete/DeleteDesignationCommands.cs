using AutoMapper;
using FluentValidation;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Common.Helper.Helper;
using Vrms.Customer.Application.Interface;
using Vrms.Customer.Domain.Interface;
using Vrms.Customer.Domain.Interface.master;
using Vrms.Customer.Domain.Models.master;

namespace Vrms.Customer.Application.Features.Master.Designation.Commands.Delete;

public class DeleteDesignationCommands : IRequest<Result>
{
    public required string? DesignationUniqId { get; set; }
    public string? DeletedBy { get; set; }
    public string? SessionId { get; set; }


    internal class DeleteDesignationCommandsHandler(
        IDesignationRepository designationRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoDbSessionService mongoDbSessionService,
        ISystemSessionService systemSessionService,
        IValidator<DeleteDesignationCommands> validator)
        : IRequestHandler<DeleteDesignationCommands, Result>
    {
        private readonly ErrorHelper _errorHelper = new();

        public async Task<Result> Handle(DeleteDesignationCommands request,
            CancellationToken cancellationToken)
        {
            // request.ContactGroupId = Guid.NewGuid().ToString();
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
                return Result.Failure(
                    validationResult.Errors.Select(e => e.ErrorMessage)
                );
            using var session = await mongoDbSessionService.StartDatabaseSession(cancellationToken);
            var systemSessionDetails = await systemSessionService.ValidateSessionAsync(
                request.DeletedBy, request.SessionId, cancellationToken);
            if (systemSessionDetails == null)
                return _errorHelper.CreateErrorResult("SESSION_EXPIRE", "Request cannot be null");
            var childSpan = sentryHub.GetSpan()?.StartChild("DELETE_DESIGNATION");
            try
            {
                session.StartTransaction();
                // var contactGroup = mapper.Map<ContactGroupEntity>(request);
                DeleteDesignationRequest deleteDesignationRequest = new()
                {
                    DesignationUniqId = request.DesignationUniqId,
                    DeletedBy = systemSessionDetails.UserId,
                    SessionId = systemSessionDetails.SessionId
                };

                var result =
                    await designationRepository.DeleteAsync(deleteDesignationRequest, session,
                        cancellationToken);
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