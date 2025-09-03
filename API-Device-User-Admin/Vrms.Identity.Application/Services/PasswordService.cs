using System.Security.Cryptography;
using System.Text;
using Konscious.Security.Cryptography;
using Vrms.Identity.Application.Interface;

namespace Vrms.Identity.Application.Services;

public class PasswordService:IPasswordService
{
    public (byte[] Hash, byte[] Salt) HashPassword(string password)
    {
        var salt = GenerateSalt();
        using var hasher = new Argon2id(Encoding.UTF8.GetBytes(password))
        {
            Salt = salt,
            DegreeOfParallelism = Environment.ProcessorCount,
            Iterations = 4,
            MemorySize = 65536 // 64MB
        };
        var hash = hasher.GetBytes(32); // Generate a 32-byte hash
        return (hash, salt); // Return both the hash and saltnerate a 32-byte hash
    }

    public bool VerifyPassword(string password, byte[] hashedPassword, byte[] salt)
    {
        using var hasher = new Argon2id(Encoding.UTF8.GetBytes(password))
        {
            Salt = salt,
            DegreeOfParallelism = Environment.ProcessorCount,
            Iterations = 4,
            MemorySize = 65536
        };

        var newHash = hasher.GetBytes(32);
        return new HashComparer().Equals(hashedPassword, newHash);
    }

    private byte[] GenerateSalt(int length = 16)
    {
        var salt = new byte[length];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(salt);
        return salt;
    }

}
public class HashComparer
{
    public bool Equals(byte[] a, byte[] b)
    {
        if (a.Length != b.Length) return false;
        return !a.Where((t, i) => t != b[i]).Any();
    }
}
