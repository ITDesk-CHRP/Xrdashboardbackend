using FluentValidation;
using Vrms.Customer.Application.Features.Employee.Commands.Update;
using Vrms.Customer.Application.Features.Master.Department.Commands.Update;

namespace Vrms.Customer.Application.Features.Employee.Validators.Update;

public class UpdateEmployeeRequestValidator : AbstractValidator<UpdateEmployeeCommands>
{
}