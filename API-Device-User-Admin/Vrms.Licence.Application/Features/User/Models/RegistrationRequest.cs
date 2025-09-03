namespace Avinyacrm.Identity.Application.Features.User.Models;

public class RegistrationRequest
{
    public string? MobileMo { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
    public string? ConfirmPassword { get; set; }
    public string? Name { get; set; }
}