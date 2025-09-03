using FluentValidation;
using Vrms.Licence.Application.Features.License.Commands;

namespace Vrms.Licence.Application.Features.License.Validators.Create;

public class CreateLicenceIdentityRequestValidator : AbstractValidator<LicenseRequestCommands>
{
    public CreateLicenceIdentityRequestValidator()
    {
       
    }
}