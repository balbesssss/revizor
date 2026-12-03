using Revizor_Service.Domain.Entity;

namespace Revizor_Service.Application.Interface;

public interface IRoleRepoitory
{
    Task DeleteAsync(Guid Id, CancellationToken ct);
    Task<Role?> GetByIdAsync(Guid Id, CancellationToken ct);
    Task AddAsync(Role dto, CancellationToken ct);
    Task UpdateAsync(Guid id, string name, CancellationToken ct);
    Task SaveChangesAsync (CancellationToken ct);
    Task<List<Role>?> GetAllAsync (CancellationToken ct);
}