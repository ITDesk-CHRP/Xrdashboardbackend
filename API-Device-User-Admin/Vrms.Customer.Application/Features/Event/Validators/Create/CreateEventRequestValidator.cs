using FluentValidation;
using Vrms.Customer.Application.Features.Employee.Commands.Create;
using Vrms.Customer.Application.Features.Event.Commands.Create;

namespace Vrms.Customer.Application.Features.Event.Validators.Create;

public class CreateEventRequestValidator : AbstractValidator<CreateEventCommands>
{
    public CreateEventRequestValidator()
    {
        RuleFor(x => x.EventTitle)
            .NotEmpty().WithMessage("Event Name is required.")
            .MinimumLength(5).WithMessage("Event Name must be at least 5 characters long.")
            .MaximumLength(30).WithMessage("Event Name must not exceed 150 characters.");
        RuleFor(x => x.EventStartDate)
            .NotEmpty().WithMessage("Event Start Date is required.");
        RuleFor(x => x.EventStartDate)
            .NotEmpty().WithMessage("Event End Date is required.");
        
        // RuleFor(x => x.SessionId)
        //     .NotEmpty().WithMessage("SessionId is required.");
    }
}