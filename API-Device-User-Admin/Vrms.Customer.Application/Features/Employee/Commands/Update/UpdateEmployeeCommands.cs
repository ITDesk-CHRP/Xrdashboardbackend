using AutoMapper;
using FluentValidation;
using MediatR;
using Vrms.Common.Entity.Customer;
using Vrms.Common.Error.Result;
using Vrms.Common.Helper.Helper;
using Vrms.Customer.Application.Interface;
using Vrms.Customer.Domain.Interface;
using Vrms.Customer.Domain.Interface.Employee;
using Vrms.Customer.Domain.Interface.master;
using Vrms.Customer.Domain.Models.master;

namespace Vrms.Customer.Application.Features.Employee.Commands.Update;

public class UpdateEmployeeCommands : IRequest<Result>
{
    public string? EmployeeUniqId { get; set; }
    public string? EmailId { get; set; }
    public string? MobileNumber { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? EmployeeCode { get; set; }
    public string? EmployeeType { get; set; }
    public string? UserLoginId { get; set; }
    public string? DepartmentUniqId { get; set; }
    public string? DesignationUniqId { get; set; }
    public string? CompanyUniqId { get; set; }
    public string? LicenseGuid { get; set; }
    public string? LicenseKey { get; set; }
    public string? SystemUserType { get; set; }
    public string? ModifiedBy { get; set; }
    public string? SessionId { get; set; }
    public string? Aadharcard { get; set; }
    public string? Country { get; set; } = "India";
    public string? State { get; set; }
    public string? City { get; set; }
    public string? PreferredLanguage { get; set; }
    private string? EmployeeUniqueCode { get; set; }
    

    internal class UpdateEmployeeCommandsHandler(
        IEmployeeRepository employeeRepository,
        IMapper mapper,
        IHub sentryHub,
        ISystemSessionService systemSessionService,
        IValidator<UpdateEmployeeCommands> validator)
        : IRequestHandler<UpdateEmployeeCommands, Result>
    {
        private readonly ErrorHelper _errorHelper = new();

        public async Task<Result> Handle(UpdateEmployeeCommands request,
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
                return _errorHelper.CreateErrorResult("SESSION_EXPIRE", "Your session has expired.");
         
            var childSpan = sentryHub.GetSpan()?.StartChild("UPDATE_BUSINESS_TYPE");
            try
            {
                
                // var contactGroup = mapper.Map<ContactGroupEntity>(request);
                EmployeeMasterIdentityEntity updateEmployee = new EmployeeMasterIdentityEntity
                {
                    EmployeeUniqId = request.EmployeeUniqId,
                    EmailId = request.EmailId,
                    MobileNumber = request.MobileNumber,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    EmployeeCode = request.EmployeeCode,
                    EmployeeType = request.EmployeeType,
                    UserLoginId = request.UserLoginId,
                    DepartmentUniqId = request.DepartmentUniqId,
                    DesignationUniqId = request.DesignationUniqId,
                    LicenseGuid = request.LicenseGuid,
                    LicenseKey = request.LicenseKey,
                    SystemUserType = request.SystemUserType,
                    CreatedBy = request.ModifiedBy,
                    CreatedOn = DateTime.UtcNow,
                    SessionId = request.SessionId,
                    Country = request.Country,
                    State = request.State,
                    City = request.City,
                    Aadharcard = request.Aadharcard,
                    PreferredLanguage = request.PreferredLanguage,
                    EmployeeUniqueCode = request.EmployeeUniqueCode,
                    CompanyUniqId = request.CompanyUniqId,
                };

                var result =
                    await employeeRepository.UpdateAsync(updateEmployee,
                        cancellationToken);
                if (result.IsSuccess)
                {
                   
                    childSpan?.Finish(SpanStatus.Ok);
                    return result;
                   
                }
                else
                {
                   
                    return result;
                }

               
            }
            catch (Exception ex)
            {
               
                childSpan?.Finish(ex);
                return _errorHelper.CreateErrorResult("EXCEPTION", ex.Message);
            }
        }
    }
}