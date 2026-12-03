using Revizor_Service.Application.Interface;
using Revizor_Service.Domain.Entity;

namespace Revizor_Service.Application.Handler;

public class RoleHandler(IRoleRepoitory repo)
{
    public async Task CreateAsync(string name, CancellationToken ct)
    {
        var role = new Role(name);
        await repo.AddAsync(role,ct);
    }

    public async Task<Role?> GetByIdAsync(Guid id,CancellationToken ct)
    {
        var role = await repo.GetByIdAsync(id, ct);
        return role;
    }

    public async Task UpdateAsync(Guid id, string name, CancellationToken ct)
    {
        var role = await repo.GetByIdAsync(id, ct);
        role.Update(name);
        repo.SaveChangesAsync(ct);
    } 

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        await repo.DeleteAsync(id, ct);
    } 
}
