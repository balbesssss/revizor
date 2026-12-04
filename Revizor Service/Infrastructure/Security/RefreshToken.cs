using System.Security.Cryptography;
using System.Text;
using Revizor_Service.Application.Interface;

namespace Revizor_Service.Services;

public class RefreshToken : IRefreshTokenProvider
{
    public string GenerateRefreshToken() 
    {
        var randomNumber = new byte[32];
        using var rnd = RandomNumberGenerator.Create();
        rnd.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber)
            .Replace('+', '-')
            .Replace('/', '_')
            .Replace("=", "");
    }

    public string HashRefreshToken(string refreshToken)
    {
        return Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));
    }
}
