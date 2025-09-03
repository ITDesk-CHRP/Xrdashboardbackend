using FluentValidation;
using Vrms.Customer.Application.Features.Employee.Commands.Create;


namespace Vrms.Customer.Application.Features.Employee.Validators.Create;

public class CreateEmployeeRequestValidator : AbstractValidator<CreateEmployeeCommands>
{
    public CreateEmployeeRequestValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage(" First Name is required.")
            .MinimumLength(5).WithMessage("First Name must be at least 5 characters long.")
            .MaximumLength(30).WithMessage("First Name must not exceed 30 characters.");
        // RuleFor(x => x.CreatedBy)
        //     .NotEmpty().WithMessage("CreatedBy is required.");
        //
        // RuleFor(x => x.SessionId)
        //     .NotEmpty().WithMessage("SessionId is required.");
    }
}