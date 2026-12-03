using Microsoft.EntityFrameworkCore;
using Revizor_Service.Application.Interface;
using Revizor_Service.Database;
using Revizor_Service.Domain.Entity;

namespace Revizor_Service.Infrastructure;

public class RoleRepository(AppDbContext db) : IRoleRepoitory
{
    public async Task AddAsync(Role role, CancellationToken ct)
    {
        await db.Roles.AddAsync(role,ct);
    }

    public void DeleteAsync(Role role, CancellationToken ct)
    {
        db.Remove(role);
    }

    public Task<List<Role>?> GetAllAsync(CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<Role?> GetByIdAsync(int roleId, CancellationToken ct)
    {
        return db.Roles.FirstOrDefaultAsync(r=> r.Id == roleId, ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await db.SaveChangesAsync(ct);
    }
}
