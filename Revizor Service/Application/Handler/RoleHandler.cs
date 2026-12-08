using Revizor_Service.Application.Interface;
using Revizor_Service.Domain.Entity;

namespace Revizor_Service.Application.Handler;

public class RoleHandler(IRoleRepoitory repo)
{
    public async Task CreateAsync(string name, CancellationToken ct)
    {
        var role = new Role(name);
        await repo.AddAsync(role, ct);
        await repo.SaveChangesAsync(ct);
    }

    public Task<List<Role>> GetAllAsync(CancellationToken ct)
    {
        return repo.GetAllAsync(ct);
    }

    public Task<Role?> GetByIdAsync(int roleId, CancellationToken ct)
    {
        return repo.GetByIdAsync(roleId, ct);
    }

    public async Task UpdateAsync(int roleId, string name, CancellationToken ct)
    {
        var role = await repo.GetByIdAsync(roleId, ct) ?? throw new KeyNotFoundException("role not found");
        role.Update(name);
        await repo.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int roleId, CancellationToken ct)
    {
        var role = await repo.GetByIdAsync(roleId, ct) ?? throw new KeyNotFoundException("role not found");
        repo.DeleteAsync(role, ct);
        await repo.SaveChangesAsync(ct);
    }
}
