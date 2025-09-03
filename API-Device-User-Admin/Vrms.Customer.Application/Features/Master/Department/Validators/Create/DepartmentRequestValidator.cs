using FluentValidation;
using Vrms.Customer.Application.Features.Master.Department.Commands.Create;

namespace Vrms.Customer.Application.Features.Master.Department.Validators.Create;

public class DepartmentRequestValidator : AbstractValidator<CreateDepartmentCommands>
{
    public DepartmentRequestValidator()
    {
        RuleFor(x => x.DepartmentName)
            .NotEmpty().WithMessage(" Department Name is required.")
            .MinimumLength(5).WithMessage("Department Name must be at least 5 characters long.")
            .MaximumLength(30).WithMessage("Department Name must not exceed 30 characters.");
        RuleFor(x => x.CreatedBy)
            .NotEmpty().WithMessage("CreatedBy is required.");

        RuleFor(x => x.SessionId)
            .NotEmpty().WithMessage("SessionId is required.");
    }
}