using Revizor_Service.Application.Interface;
namespace Revizor_Service.Infrastructure.Security;

public class PasswordHasher : IPasswordHasher
{
    public string Hash(string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(password);
        return BCrypt.Net.BCrypt.EnhancedHashPassword(password, workFactor: 12);
    }

    public bool Verify(string password, string hashPassword)
    {
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(hashPassword))
            return false;
            
        return BCrypt.Net.BCrypt.EnhancedVerify(password, hashPassword);
    }
}
