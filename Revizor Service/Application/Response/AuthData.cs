namespace Revizor_Service.Application.Response;

public record AuthData
(
    string AccessToken,
    string RefreshToken,
    DateTime RefreshExpireTime
);
