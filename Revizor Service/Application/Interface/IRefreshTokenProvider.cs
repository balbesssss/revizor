namespace Revizor_Service.Application.Interface;

public interface IRefreshTokenProvider
{
    string GenerateRefreshToken();
    string HashRefreshToken(string refreshToken);
}
