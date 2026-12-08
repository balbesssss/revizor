using Revizor_Service.Application.Command.Security;
using Revizor_Service.Application.Response;
using Revizor_Service.Domain.Entity;

namespace Revizor_Service.Application.Interface;

public interface IUserRepository
{
    Task<User?> GetUserByRefreshToken(string hashRefreshToken, CancellationToken ct);
    Task<User?> GetUserToLogin(LoginCommand dto, CancellationToken ct);
    void DeleteAsync(User user);
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(User user, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
    Task<PagedResults<UserResponse>> GetAllAsync
    (
        int page,
        int pageSize,
        string? search,
        string? sortBy,
        bool desc,
        CancellationToken ct
    );
}
