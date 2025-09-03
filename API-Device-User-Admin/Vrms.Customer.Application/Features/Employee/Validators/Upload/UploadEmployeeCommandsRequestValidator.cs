using FluentValidation;
using Vrms.Customer.Application.Features.Employee.Commands.Upload;
using Vrms.Customer.Application.Features.Master.Department.Commands.Update;

namespace Vrms.Customer.Application.Features.Employee.Validators.Upload;

public class UploadEmployeeCommandsRequestValidator : AbstractValidator<UploadEmployeeCommands>
{
}