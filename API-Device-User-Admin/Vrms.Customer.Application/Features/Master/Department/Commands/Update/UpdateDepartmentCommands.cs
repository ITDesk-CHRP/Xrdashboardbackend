using AutoMapper;
using FluentValidation;
using MediatR;
using Vrms.Common.Error.Result;
using Vrms.Common.Helper.Helper;
using Vrms.Customer.Application.Interface;
using Vrms.Customer.Domain.Interface;
using Vrms.Customer.Domain.Interface.master;
using Vrms.Customer.Domain.Models.master;

namespace Vrms.Customer.Application.Features.Master.Department.Commands.Update;

public class UpdateDepartmentCommands : IRequest<Result>
{
    public required string? DepartmentUniqId { get; set; }
    public required string? DepartmentName { get; set; }
    public string? MasterDepartmentId { get; set; } = "0";
    public string? ModifiedBy { get; set; }
    public string? SessionId { get; set; }
    public int? IsActive { get; set; }

    internal class UpdateDepartmentCommandsHandler(
        IDepartmentRepository departmentRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoDbSessionService mongoDbSessionService,
        ISystemSessionService systemSessionService,
        IValidator<UpdateDepartmentCommands> validator)
        : IRequestHandler<UpdateDepartmentCommands, Result>
    {
        private readonly ErrorHelper _errorHelper = new();

        public async Task<Result> Handle(UpdateDepartmentCommands request,
            CancellationToken cancellationToken)
        {
            // request.ContactGroupId = Guid.NewGuid().ToString();
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
                return Result.Failure(
                    validationResult.Errors.Select(e => e.ErrorMessage)
                );
            var systemSessionDetails = await systemSessionService.ValidateSessionAsync(
                request.ModifiedBy, request.SessionId, cancellationToken);
            if (systemSessionDetails == null)
                return _errorHelper.CreateErrorResult("SESSION_EXPIRE", "Request cannot be null");
            using var session = await mongoDbSessionService.StartDatabaseSession(cancellationToken);
            var childSpan = sentryHub.GetSpan()?.StartChild("UPDATE_BUSINESS_TYPE");
            try
            {
                session.StartTransaction();
                // var contactGroup = mapper.Map<ContactGroupEntity>(request);
                UpdateDepartmentRequest updateDepartmentRequest = new()
                {
                    DepartmentUniqId = request.DepartmentUniqId,
                    DepartmentName = request.DepartmentName,
                    MasterDepartmentId = request.MasterDepartmentId,
                    ModifiedBy = systemSessionDetails.UserId,
                    SessionId = systemSessionDetails.SessionId,
                    IsActive = request.IsActive
                };

                var result =
                    await departmentRepository.UpdateAsync(updateDepartmentRequest, session,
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