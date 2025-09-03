using FluentValidation;
using Vrms.Customer.Application.Features.Master.Designation.Commands.Create;

namespace Vrms.Customer.Application.Features.Master.Designation.Validators.Create;

public class DesignationRequestValidator : AbstractValidator<CreateDesignationCommands>
{
    public DesignationRequestValidator()
    {
        RuleFor(x => x.DesignationName)
            .NotEmpty().WithMessage(" Designation Name is required.")
            .MinimumLength(5).WithMessage("Designation Name must be at least 5 characters long.")
            .MaximumLength(30).WithMessage("Designation Name must not exceed 30 characters.");
        // RuleFor(x => x.CreatedBy)
        //     .NotEmpty().WithMessage("CreatedBy is required.");
        //
        // RuleFor(x => x.SessionId)
        //     .NotEmpty().WithMessage("SessionId is required.");
    }
}