namespace Vrms.Common.Models.Identity.User;

public class LoginRequest
{
  
    public string? UserLoginId { get; init; }
    public string? Password { get; init; }
    public string? CompanyCode { get; init; }
    public string? LocationCode { get; init; }
    public string? BranchCode { get; init; }
    public string? NodeCode { get; init; }
    public string? FinancialYear { get; init; }
    public string? IpAddress { get; init; }
    public string? Longitude { get; init; }
    public string? Latitude { get; init; }
    public string? Accuracy { get; set; }
    public string? DeviceInfo { get; init; }
    public string? LocationInfo { get; init; }
    public string? OfflineDeviceId { get; init; }
}

public class ForgetPasswordRequest
{
    public string? EmailId { get; init; }
    public string? MobileNumber { get; init; }
    public byte[]? PasswordHash { get; init; }
    public byte[]? PasswordSalt { get; init; }
    public string? RequestCode { get; init; }
    public string? IpAddress { get; init; }
    public string? Longitude { get; init; }
    public string? Latitude { get; init; }
    public string? Accuracy { get; set; }
    public string? DeviceInfo { get; init; }
    public string? LocationInfo { get; init; }
}