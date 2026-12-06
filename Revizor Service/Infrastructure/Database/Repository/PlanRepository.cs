using Microsoft.EntityFrameworkCore;
using Revizor_Service.Application.Interface;
using Revizor_Service.Domain.Entity;

namespace Revizor_Service.Infrastructure.Database.Repository;

public class PlanRepository(AppDbContext db) : IPlanRepoitory
{
    public async Task AddAsync(Plan plan, CancellationToken ct)
    {
        await db.Plans.AddAsync(plan, ct);
    }

    public void DeleteAsync(Plan plan)
    {
        db.Plans.Remove(plan);
    }

    public Task<List<Plan>> GetAllAsync(CancellationToken ct)
    {
        return db.Plans.ToListAsync(ct);
    }

    public Task<Plan?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return db.Plans.FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public Task<Plan?> GetCurrentPlan(CancellationToken ct)
    {
        return db.Plans.Where(p => !p.IsArchived).FirstOrDefaultAsync(ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await db.SaveChangesAsync(ct);
    }
}