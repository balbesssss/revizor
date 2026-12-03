namespace Revizor_Service.Application.Interface;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hashPassword);
}
