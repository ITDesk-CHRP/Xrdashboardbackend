using AutoMapper;
using ClosedXML.Excel;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Vrms.Common.Entity.Customer;
using Vrms.Common.Error.Result;
using Vrms.Common.Helper.Helper;
using Vrms.Customer.Application.Interface;
using Vrms.Customer.Domain.Interface;
using Vrms.Customer.Domain.Interface.Employee;

namespace Vrms.Customer.Application.Features.Employee.Commands.Upload;

public class UploadEmployeeCommands : IRequest<Result>
{
    public IFormFile File { get; set; }
    private string? CreatedBy { get; set; }
    private string? SessionId { get; set; }
    private string? Password { get; set; }
    private string? EmployeeUniqueCode { get; set; }
    private string? CompanyUniqId { get; set; }


    internal class UploadEmployeeCommandsHandler(
        IEmployeeRepository employeeRepository,
        IMapper mapper,
        IHub sentryHub,
        IPasswordService passwordService,
       
        ISystemSessionService systemSessionService,
        IValidator<UploadEmployeeCommands> validator)
        : IRequestHandler<UploadEmployeeCommands, Result>
    {
        private readonly ErrorHelper _errorHelper = new();

        public async Task<Result> Handle(UploadEmployeeCommands request, CancellationToken cancellationToken)
        {
          
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_EMPLOYEE");
            var systemSessionDetails = await systemSessionService.ValidateSessionAsync(
                request.CreatedBy, request.SessionId, cancellationToken);

            if (systemSessionDetails == null)
                return _errorHelper.CreateErrorResult("SESSION_EXPIRE", "Request cannot be null");
            if (request.File.Length == 0)
                return null;

            try
            {
                using var stream = new MemoryStream();
                await request.File.CopyToAsync(stream);
                stream.Position = 0;
                using var workbook = new XLWorkbook(stream);
                var worksheet = workbook.Worksheets.First(); // Get first sheet
                var rowCount = worksheet.RowsUsed().Count();
                var columnCount = worksheet.ColumnsUsed().Count();
                var data = new List<Dictionary<string, string>>(); // List to store row data
                var headers = new List<string>();
                for (int col = 1; col <= columnCount; col++)
                {
                    headers.Add(worksheet.Cell(1, col).GetString().Trim());
                }
                // Loop through rows, starting from row 2 (assuming row 1 is the header)
                for (int row = 2; row <= rowCount; row++)
                {
                    var rowData = new Dictionary<string, string>();
                    for (int col = 1; col <= columnCount; col++)
                    {
                        var value = worksheet.Cell(row, col).GetString();
                        rowData[headers[col - 1]] = string.IsNullOrWhiteSpace(value) ? "" : value;
                    }
                    data.Add(rowData);
                }

                foreach (var item in data)
                {
                    request.CreatedBy = systemSessionDetails.UserId;
                    request.SessionId = systemSessionDetails.SessionId;
                    string _emploueeUniqueCode = "";
                    if (!string.IsNullOrEmpty(item["Aadhar card"]))
                    {
                        request.EmployeeUniqueCode = item["Aadhar card"];
                    }
                    else if (!string.IsNullOrEmpty(item["MobileNumber"]))
                    {
                        request.EmployeeUniqueCode  = item["MobileNumber"];
                    }
                    else if (!string.IsNullOrEmpty(item["EmailId"]))
                    {
                        request.EmployeeUniqueCode  = item["EmailId"];
                    }
                    if (string.IsNullOrEmpty(request.Password))
                    {
                        request.Password  = "Emp@123";
                    }
                    
                    (byte[] passwordHash, byte[] passwordSalt) = (null, null);
                    (passwordHash, passwordSalt) = passwordService.HashPassword(request.Password);
                    EmployeeMasterIdentityEntity employeeMasterIdentityEntity = new EmployeeMasterIdentityEntity
                    {
                        EmployeeUniqId = Guid.NewGuid()
                            .ToString(),
                        EmailId = item["EmailId"],
                        MobileNumber = item["MobileNumber"],
                        FirstName = item["First name"],
                        LastName = item["Last name"],
                        EmployeeCode = "",
                        EmployeeType = item["EmployeeType"],
                        UserLoginId = "",
                        DepartmentUniqId = item["Department"],
                        DesignationUniqId = item["Designation"],
                        LicenseGuid = "",
                        LicenseKey = "",
                        SystemUserType = "EMPLOYEE",
                        CreatedBy = request.CreatedBy,
                        CreatedOn = DateTime.UtcNow,
                        SessionId = request.SessionId,
                        PasswordHash = passwordHash,
                        PasswordSalt = passwordSalt,
                        Country = "India",
                        State = item["State"],
                        City = item["City"],
                        PreferredLanguage = item["Preferred Language"],
                        EmployeeUniqueCode = request.EmployeeUniqueCode,
                        CompanyUniqId = request.CompanyUniqId
                    };
                    var result = await employeeRepository.UploadAsync(employeeMasterIdentityEntity, cancellationToken);
                }
                
                
               

                
                return new Result<string>( "SUCCESS", "File Uploaded successfully");
             //   return $"Successfully processed {data.Count} records from the Excel file.";
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                
                return null;
                //   return $"Error processing Excel file: {ex.Message}";
            }
        }
    }
}