using FluentValidation;
using Vrms.Licence.Application.Features.Organization.Commands;

namespace Vrms.Licence.Application.Features.Organization.Validators.Create;

public class CreateOrganizationIdentityRequestValidator : AbstractValidator<OrganizationIdentityRequestCommands>
{
    public CreateOrganizationIdentityRequestValidator()
    {
        // RuleFor(x => x.OrganizationEmailId)
        //     .NotEmpty().WithMessage("{PropertyName} Name is required")
        //     .MaximumLength(50).WithMessage("First Name must not exceed 50 characters");
        // RuleFor(x => x.NameOffClientBusiness)
        //     .NotEmpty().WithMessage("First Name is required")
        //     .MaximumLength(50).WithMessage("First Name must not exceed 50 characters");
    }
}