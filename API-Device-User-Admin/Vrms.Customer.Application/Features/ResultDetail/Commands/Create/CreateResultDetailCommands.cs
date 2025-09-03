using AutoMapper;
using FluentValidation;
using MediatR;
using Vrms.Common.Entity.Master;
using Vrms.Common.Entity.ResultDetail;
using Vrms.Common.Error.Result;
using Vrms.Common.Helper.Helper;
using Vrms.Customer.Application.Features.Master.Department.Commands.Create;
using Vrms.Customer.Application.Interface;
using Vrms.Customer.Domain.Interface;
using Vrms.Customer.Domain.Interface.master;
using Vrms.Customer.Domain.Interface.ResultDetail;

namespace Vrms.Customer.Application.Features.ResultDetail.Commands.Create;

public class CreateResultDetailCommands : IRequest<Result>
{
    private string? ResultUniqId { get; set; }
    public string? EmployeeUniqId { get; set; }
    public string? ModuleUniqId { get; set; }
    public decimal? Score { get; set; }
    public string? PassFailStatus { get; set; }
    public ResultDetailLog? ResultDetailLog { get; set; }
    public string? CreatedBy { get; set; }
    public string? SessionId { get; set; }
   

    internal class CreateResultDetailCommandsHandler(
        IResultRepository resultRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoDbSessionService mongoDbSessionService,
        ISystemSessionService systemSessionService,
        IValidator<CreateDepartmentCommands> validator)
        : IRequestHandler<CreateResultDetailCommands, Common.Error.Result.Result>
    {
        private readonly ErrorHelper _errorHelper = new();

        public async Task<Result> Handle(CreateResultDetailCommands request, CancellationToken cancellationToken)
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
                ResultDetailEntity resultDetailEntity = new ResultDetailEntity
                {
                  
                    ResultUniqId = Guid.NewGuid().ToString(),
                    EmployeeUniqId = request.EmployeeUniqId,
                    ModuleUniqId=request.ModuleUniqId,
                    ResultDetailLog = request.ResultDetailLog,
                    Score=request.Score,
                    PassFailStatus=request.PassFailStatus,
                    CreatedBy = request.CreatedBy,
                    CreatedOn = DateTime.UtcNow,
                    SessionId = request.SessionId,
                };
                //var department = mapper.Map<DepartmentEntity>(request);
                var result = await resultRepository.CreateAsync(resultDetailEntity, session, cancellationToken);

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