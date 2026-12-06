namespace Revizor_Service.Application.Interface;

public interface ICurrentUserService
{
    Guid UserId { get; }
    bool IsAdmin { get; }
    string Role { get; }
}
