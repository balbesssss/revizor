using System.Security.Claims;
using Revizor_Service.Application.Interface;

namespace Revizor_Service.Infrastructure.Security;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;
    public Guid UserId 
    {
        get
        {
            return Guid.TryParse(User?.FindFirstValue(ClaimTypes.NameIdentifier), out Guid userId) ? userId : throw new UnauthorizedAccessException("User not authorized");
        }
    }
    public bool IsAdmin => User?.IsInRole("admin") ?? false;

    public string Role => User?.FindFirstValue(ClaimTypes.Role) ?? "undefined";
}
