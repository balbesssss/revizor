using Revizor_Service.Domain.Entity;

namespace Revizor_Service.Application.Interface;

public interface IJwtProvider
{
    string GenToken(User user);
}