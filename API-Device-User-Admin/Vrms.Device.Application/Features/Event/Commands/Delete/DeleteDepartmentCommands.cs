// using AutoMapper;
// using FluentValidation;
// using MediatR;
// using Vrms.Common.Error.Result;
// using Vrms.Common.Helper.Helper;
// using Vrms.Customer.Application.Interface;
// using Vrms.Customer.Domain.Interface;
// using Vrms.Customer.Domain.Interface.master;
// using Vrms.Customer.Domain.Models.master;
//
// namespace Vrms.Customer.Application.Features.Master.Department.Commands.Delete;
//
// public class DeleteDepartmentCommands : IRequest<Result>
// {
//     public required string? DepartmentId { get; set; }
//     public string? DeletedBy { get; set; }
//     public string? SessionId { get; set; }
//
//
//     internal class DeleteDepartmentCommandsHandler(
//         IDepartmentRepository departmentRepository,
//         IMapper mapper,
//         IHub sentryHub,
//         IMongoDbSessionService mongoDbSessionService,
//         ISystemSessionService systemSessionService,
//         IValidator<DeleteDepartmentCommands> validator)
//         : IRequestHandler<DeleteDepartmentCommands, Result>
//     {
//         private readonly ErrorHelper _errorHelper = new();
//
//         public async Task<Result> Handle(DeleteDepartmentCommands request,
//             CancellationToken cancellationToken)
//         {
//             // request.ContactGroupId = Guid.NewGuid().ToString();
//             var validationResult = await validator.ValidateAsync(request, cancellationToken);
//             if (!validationResult.IsValid)
//                 return Result.Failure(
//                     validationResult.Errors.Select(e => e.ErrorMessage)
//                 );
//             using var session = await mongoDbSessionService.StartDatabaseSession(cancellationToken);
//             var childSpan = sentryHub.GetSpan()?.StartChild("DELETE_DEPARTMENT");
//             var systemSessionDetails = await systemSessionService.ValidateSessionAsync(
//                 request.DeletedBy, request.SessionId, cancellationToken);
//             if (systemSessionDetails == null)
//                 return _errorHelper.CreateErrorResult("SESSION_EXPIRE", "Request cannot be null");
//             try
//             {
//                 session.StartTransaction();
//                 // var contactGroup = mapper.Map<ContactGroupEntity>(request);
//                 DeleteDepartmentRequest deleteDepartmentRequest = new()
//                 {
//                     DepartmentId = request.DepartmentId,
//                     DeletedBy = systemSessionDetails.UserId,
//                     SessionId = systemSessionDetails.SessionId
//                 };
//
//                 var result =
//                     await departmentRepository.DeleteAsync(deleteDepartmentRequest, session,
//                         cancellationToken);
//                 if (!result.IsSuccess)
//                 {
//                     await session.AbortTransactionAsync(cancellationToken);
//                     return result;
//                 }
//
//                 await session.CommitTransactionAsync(cancellationToken);
//                 childSpan?.Finish(SpanStatus.Ok);
//                 return result;
//             }
//             catch (Exception ex)
//             {
//                 await session.AbortTransactionAsync(cancellationToken);
//                 childSpan?.Finish(ex);
//                 return _errorHelper.CreateErrorResult("EXCEPTION", ex.Message);
//             }
//         }
//     }
// }