using AutoMapper;
using ClosedXML.Excel;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Vrms.Common.Entity.Master;
using Vrms.Common.Error.Result;
using Vrms.Common.Helper.Helper;
using Vrms.Customer.Application.Features.Master.Department.Commands.Create;
using Vrms.Customer.Application.Interface;
using Vrms.Customer.Domain.Interface;
using Vrms.Customer.Domain.Interface.master;

namespace Vrms.Customer.Application.Features.Master.Department.Commands.Upload;

public class UploadDepartmentCommands : IRequest<Result>
{
    public IFormFile File { get; set; }
    private string? CreatedBy { get; set; }
    private string? SessionId { get; set; }

    internal class UploadDepartmentCommandsHandler(
        IDepartmentRepository departmentRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoDbSessionService mongoDbSessionService,
        ISystemSessionService systemSessionService,
        IValidator<UploadDepartmentCommands> validator)
        : IRequestHandler<UploadDepartmentCommands, Result>
    {
        private readonly ErrorHelper _errorHelper = new();

        public async Task<Result> Handle(UploadDepartmentCommands request, CancellationToken cancellationToken)
        {
          
            using var session = await mongoDbSessionService.StartDatabaseSession(cancellationToken);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_BUSINESS_TYPE");
            var systemSessionDetails = await systemSessionService.ValidateSessionAsync(
                request.CreatedBy, request.SessionId, cancellationToken);

            if (systemSessionDetails == null)
                return _errorHelper.CreateErrorResult("SESSION_EXPIRE", "Request cannot be null");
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
                session.StartTransaction();
                request.CreatedBy = systemSessionDetails.UserId;
                request.SessionId = systemSessionDetails.SessionId;
                foreach (var item in data)
                {
                    DepartmentEntity departmentEntity = new DepartmentEntity
                    {
                        DepartmentUniqId = Guid.NewGuid().ToString(),
                        DepartmentName = item["departmentName"],
                        CreatedBy = request.CreatedBy,
                        CreatedOn = DateTime.UtcNow,
                        SessionId = request.SessionId,
                    };
                    //var department = mapper.Map<DepartmentEntity>(request);
                    var result = await departmentRepository.CreateAsync(departmentEntity, session, cancellationToken);
                }

                return new Result<string>( "SUCCESS", "File Uploaded successfully");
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