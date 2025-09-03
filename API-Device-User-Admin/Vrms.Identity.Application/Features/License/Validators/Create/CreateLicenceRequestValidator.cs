using Avinyacrm.Common.Models.Identity.License;
using FluentValidation;

namespace Avinyacrm.Identity.Application.Features.License.Validators.Create;

public class CreateLicenceIdentityRequestValidator : AbstractValidator<LicenceIdentityGenrateRequest>
{
    public CreateLicenceIdentityRequestValidator()
    {
        RuleFor(x => x.LicenceGuid)
            .NotEmpty().WithMessage("{PropertyName} Name is required")
            .MaximumLength(50).WithMessage("First Name must not exceed 50 characters");
        RuleFor(x => x.OrganizationGuid)
            .NotEmpty().WithMessage("First Name is required")
            .MaximumLength(50).WithMessage("First Name must not exceed 50 characters");
    }
}