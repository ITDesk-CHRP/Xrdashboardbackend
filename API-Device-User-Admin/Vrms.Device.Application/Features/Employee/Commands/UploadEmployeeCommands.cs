using AutoMapper;
using FluentValidation;
using MediatR;
using Vrms.Common.Entity.Customer;
using Vrms.Common.Error.Result;
using Vrms.Common.Helper.Helper;
using Vrms.Device.Application.Interface;
using Vrms.Device.Domain.Interface;
using Vrms.Device.Domain.Interface.Employee;
using Vrms.Device.Domain.Models.master;

namespace Vrms.Device.Application.Features.Employee.Commands;

public class UploadEmployeeCommands : IRequest<Result>
{
    public required string EmployeeUniqId { get; set; }
    public required string  EmployeeOfflineCode { get; set; }
    public string? Continent { get; set; }
    public string? CompanyId { get; set; }
    public string? EmailId { get; set; }
    public string? MobileNumber { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? MiddleName { get; set; }
    public string? EmployeeCode { get; set; }
    public string? EmployeeType { get; set; }
    public string? UserLoginId { get; set; }
    public string? DepartmentUniqId { get; set; }
    public string? DesignationUniqId { get; set; }
    public string? Password { get; set; }
    public string? LicenseGuid { get; set; }
    public string? LicenseKey { get; set; }
    public string? SystemUserType { get; set; }
    public string? CreatedBy { get; set; }
    public string? SessionId { get; set; }
    public string? Aadharcard { get; set; }
    public string? Country { get; set; } = "India";
    public string? State { get; set; }
    public string? City { get; set; }
    public string? PreferredLanguage { get; set; }
    private string? EmployeeUniqueCode { get; set; }
    public string? CompanyUniqId { get; set; }

    internal class UploadEmployeeCommandsHandler(
        IEmployeeRepository employeeRepository,
        IMapper mapper,
        IHub sentryHub,
        IPasswordService passwordService,
        IMongoDbSessionService mongoDbSessionService,
        ISystemSessionService systemSessionService,
        IValidator<UploadEmployeeCommands> validator)
        : IRequestHandler<UploadEmployeeCommands, Result>
    {
        private readonly ErrorHelper _errorHelper = new();

        public async Task<Result> Handle(UploadEmployeeCommands request, CancellationToken cancellationToken)
        {
            
            using var session = await mongoDbSessionService.StartDatabaseSession(cancellationToken);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_EMPLOYEE");
            var systemSessionDetails = await systemSessionService.ValidateSessionAsync(
                request.CreatedBy, request.SessionId, cancellationToken);
            if (systemSessionDetails == null)
                return _errorHelper.CreateErrorResult("SESSION_EXPIRE", "Request cannot be null");
            try
            {
                if (request.SystemUserType == "EMPLOYEE")
                {
                    request.Password = request.MobileNumber + "@123";
                }
                session.StartTransaction();
                request.CreatedBy = systemSessionDetails.UserId;
                request.SessionId = systemSessionDetails.SessionId;
                string _emploueeUniqueCode = request.EmployeeCode;
                if (!string.IsNullOrEmpty(request.Aadharcard))
                {
                    request.EmployeeUniqueCode = request.Aadharcard;
                }
                else if (!string.IsNullOrEmpty(request.MobileNumber))
                {
                    request.EmployeeUniqueCode  = request.MobileNumber;
                }
                else if (!string.IsNullOrEmpty(request.EmailId))
                {
                    request.EmployeeUniqueCode  = request.EmailId;
                }
                if (string.IsNullOrEmpty(request.Password))
                {
                    request.Password  = "Emp@123";
                }
                
                (byte[] passwordHash, byte[] passwordSalt) = (null, null);
                (passwordHash, passwordSalt) = passwordService.HashPassword(request.Password);
                EmployeeOfflineRequest employeeOfflineRequest = new EmployeeOfflineRequest
                {
                    EmployeeUniqId =request.EmployeeUniqId,
                    EmployeeOfflineCode = request.EmployeeOfflineCode,
                    Continent = request.Continent,
                    CompanyId = request.CompanyId,
                    EmailId = request.EmailId,
                    MobileNumber = request.MobileNumber,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    MiddleName = request.MiddleName,
                    CompanyUniqId = request.CompanyUniqId,
                    EmployeeCode = request.EmployeeCode,
                    EmployeeType = request.EmployeeType,
                    UserLoginId = request.UserLoginId,
                    DepartmentUniqId = request.DepartmentUniqId,
                    DesignationUniqId = request.DesignationUniqId,
                    LicenseGuid = request.LicenseGuid,
                    SystemUserType = request.SystemUserType,
                    CreatedBy = request.CreatedBy,
                    CreatedOn = DateTime.UtcNow,
                    SessionId = request.SessionId,
                    PasswordHash = passwordHash,
                    PasswordSalt = passwordSalt,
                    Country = request.Country,
                    State = request.State,
                    City = request.City,
                    PreferredLanguage = request.PreferredLanguage,
                    EmployeeUniqueCode = request.EmployeeUniqueCode
                };
                //var department = mapper.Map<DepartmentEntity>(request);
                var result = await employeeRepository.OfflineUploadAsync(employeeOfflineRequest, session, cancellationToken);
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