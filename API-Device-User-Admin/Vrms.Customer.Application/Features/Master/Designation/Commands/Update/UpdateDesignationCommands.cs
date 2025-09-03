using AutoMapper;
using FluentValidation;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Common.Helper.Helper;
using Vrms.Customer.Application.Interface;
using Vrms.Customer.Domain.Interface;
using Vrms.Customer.Domain.Interface.master;
using Vrms.Customer.Domain.Models.master;

namespace Vrms.Customer.Application.Features.Master.Designation.Commands.Update;

public class UpdateDesignationCommands : IRequest<Result>
{
    public required string? DesignationUniqId { get; set; }
    public required string? DesignationName { get; set; }
    public string? MasterDesignationId { get; set; } = "0";
    public string? ModifiedBy { get; set; }
    public string? SessionId { get; set; }
    public int? IsActive { get; set; }

    internal class UpdateDesignationCommandsHandler(
        IDesignationRepository designationRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoDbSessionService mongoDbSessionService,
        ISystemSessionService systemSessionService,
        IValidator<UpdateDesignationCommands> validator)
        : IRequestHandler<UpdateDesignationCommands, Result>
    {
        private readonly ErrorHelper _errorHelper = new();

        public async Task<Result> Handle(UpdateDesignationCommands request,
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
                request.ModifiedBy, request.SessionId, cancellationToken);
            if (systemSessionDetails == null)
                return _errorHelper.CreateErrorResult("SESSION_EXPIRE", "Request cannot be null");
            var childSpan = sentryHub.GetSpan()?.StartChild("UPDATE_BUSINESS_TYPE");
            try
            {
                session.StartTransaction();
                // var contactGroup = mapper.Map<ContactGroupEntity>(request);
                UpdateDesignationRequest updateDesignationRequest = new()
                {
                    DesignationUniqId = request.DesignationUniqId,
                    DesignationName = request.DesignationName,
                    MasterDesignationId = request.MasterDesignationId,
                    ModifiedBy = systemSessionDetails.UserId,
                    SessionId = systemSessionDetails.SessionId,
                    IsActive = request.IsActive
                };

                var result =
                    await designationRepository.UpdateAsync(updateDesignationRequest, session,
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