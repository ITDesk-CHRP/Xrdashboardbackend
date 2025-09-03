using AutoMapper;
using ClosedXML.Excel;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Vrms.Common.Entity.Master;
using Vrms.Common.Error.Result;
using Vrms.Common.Helper.Helper;
using Vrms.Customer.Application.Interface;
using Vrms.Customer.Domain.Interface;
using Vrms.Customer.Domain.Interface.master;

namespace Vrms.Customer.Application.Features.Master.Designation.Commands.Upload;

public class UploadDesignationCommands : IRequest<Result>
{
  
    public IFormFile File { get; set; }
    private string? CreatedBy { get; set; }
    private string? SessionId { get; set; }

    internal class UploadDesignationCommandsHandler(
        IDesignationRepository designationRepository,
        IMapper mapper,
        IHub sentryHub,
        IMongoDbSessionService mongoDbSessionService,
        ISystemSessionService systemSessionService,
        IValidator<UploadDesignationCommands> validator)
        : IRequestHandler<UploadDesignationCommands, Result>
    {
        private readonly ErrorHelper _errorHelper = new();

        public async Task<Result> Handle(UploadDesignationCommands request, CancellationToken cancellationToken)
        {
            // var validationResult = await validator.ValidateAsync(request, cancellationToken);
            // if (!validationResult.IsValid)
            //     return Result.Failure(
            //         validationResult.Errors.Select(e => e.ErrorMessage)
            //     );

            var systemSessionDetails = await systemSessionService.ValidateSessionAsync(
                request.CreatedBy, request.SessionId, cancellationToken);

            if (systemSessionDetails == null)
                return _errorHelper.CreateErrorResult("SESSION_EXPIRE", "Request cannot be null");
            using var session = await mongoDbSessionService.StartDatabaseSession(cancellationToken);
            var childSpan = sentryHub.GetSpan()?.StartChild("CREATE_DESIGNATION");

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
                    DesignationEntity designationEntity = new DesignationEntity
                    {
                        DesignationUniqId = Guid.NewGuid().ToString(),
                        DesignationName = item["DesignationName"],
                        CreatedBy = systemSessionDetails.UserId,
                        SessionId = request.SessionId,
                    };
                    var result = await designationRepository.CreateAsync(designationEntity, session, cancellationToken);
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