using FluentValidation;
using Vrms.Device.Application.Features.Employee.Commands;

namespace Vrms.Device.Application.Features.Employee.Validators.Upload;

public class UploadEmployeeCommandsValidator : AbstractValidator<UploadEmployeeCommands>
{
    public UploadEmployeeCommandsValidator()
    {
        // RuleFor(x => x.UserName)
        //     .NotEmpty().WithMessage(" Department Name is required.")
        //     .MinimumLength(5).WithMessage("Department Name must be at least 5 characters long.")
        //     .MaximumLength(30).WithMessage("Department Name must not exceed 30 characters.");
        // RuleFor(x => x.CreatedBy)
        //     .NotEmpty().WithMessage("CreatedBy is required.");
        //
        // RuleFor(x => x.SessionId)
        //     .NotEmpty().WithMessage("SessionId is required.");
    }
}