using AutoMapper;
using FluentValidation;
using MediatR;
using Vrms.Common.Entity.Master;
using Vrms.Common.Error.Result;
using Vrms.Common.Helper.Helper;
using Vrms.Customer.Application.Interface;
using Vrms.Customer.Domain.Interface;
using Vrms.Customer.Domain.Interface.master;

namespace Vrms.Customer.Application.Features.Master.Department.Commands.Create;

public class CreateDepartmentCommands : IRequest<Result>
{
    public string? DepartmentId { get; set; }
    public required string DepartmentName { get; set; }
 
    public string? CreatedBy { get; set; }
    public string? SessionId { get; set; }

    internal class CreateDepartmentCommandsHandler(
        IDepartmentRepository departmentRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoDbSessionService mongoDbSessionService,
        ISystemSessionService systemSessionService,
        IValidator<CreateDepartmentCommands> validator)
        : IRequestHandler<CreateDepartmentCommands, Result>
    {
        private readonly ErrorHelper _errorHelper = new();

        public async Task<Result> Handle(CreateDepartmentCommands request, CancellationToken cancellationToken)
        {
            // var validationResult = await validator.ValidateAsync(request, cancellationToken);
            // if (!validationResult.IsValid)
            //     return Result.Failure(
            //         validationResult.Errors.Select(e => e.xErrorMessage)
            //     );

            using var session = await mongoDbSessionService.StartDatabaseSession(cancellationToken);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_BUSINESS_TYPE");
            var systemSessionDetails = await systemSessionService.ValidateSessionAsync(
                request.CreatedBy, request.SessionId, cancellationToken);

            if (systemSessionDetails == null)
                return _errorHelper.CreateErrorResult("SESSION_EXPIRE", "Request cannot be null");
            try
            {
                session.StartTransaction();
                request.CreatedBy = systemSessionDetails.UserId;
                request.SessionId = systemSessionDetails.SessionId;
                DepartmentEntity departmentEntity = new DepartmentEntity
                {
                    DepartmentUniqId = Guid.NewGuid().ToString(),
                    DepartmentName = request.DepartmentName,
                    CreatedBy = request.CreatedBy,
                    CreatedOn = DateTime.UtcNow,
                    SessionId = request.SessionId,
                };
                //var department = mapper.Map<DepartmentEntity>(request);
                var result = await departmentRepository.CreateAsync(departmentEntity, session, cancellationToken);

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