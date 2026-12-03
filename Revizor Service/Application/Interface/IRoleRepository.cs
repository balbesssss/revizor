using Revizor_Service.Domain.Entity;

namespace Revizor_Service.Application.Interface;

public interface IRoleRepoitory
{
    void DeleteAsync(Role role, CancellationToken ct);
    Task<Role?> GetByIdAsync(int roleId, CancellationToken ct);
    Task AddAsync(Role role, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
    Task<List<Role>?> GetAllAsync (CancellationToken ct);
}