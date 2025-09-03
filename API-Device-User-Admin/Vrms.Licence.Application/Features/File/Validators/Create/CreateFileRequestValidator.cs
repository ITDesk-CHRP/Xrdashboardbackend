using FluentValidation;
using Vrms.Licence.Application.Features.File.Commands;
using Vrms.Licence.Application.Features.Organization.Commands;

namespace Vrms.Licence.Application.Features.File.Validators.Create;

public class CreateFileRequestValidator : AbstractValidator<FileRequestCommands>
{
    public CreateFileRequestValidator()
    {
        // RuleFor(x => x.OrganizationEmailId)
        //     .NotEmpty().WithMessage("{PropertyName} Name is required")
        //     .MaximumLength(50).WithMessage("First Name must not exceed 50 characters");
        // RuleFor(x => x.NameOffClientBusiness)
        //     .NotEmpty().WithMessage("First Name is required")
        //     .MaximumLength(50).WithMessage("First Name must not exceed 50 characters");
    }
}