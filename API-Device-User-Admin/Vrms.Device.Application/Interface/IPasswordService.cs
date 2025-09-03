namespace Vrms.Device.Application.Interface;

public interface IPasswordService
{
    (byte[] Hash, byte[] Salt) HashPassword(string password);
    bool VerifyPassword(string password, byte[] hashedPassword, byte[] salt);
}
