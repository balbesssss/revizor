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

    public async Task<(List<Plan>, int)> GetAllAsync(
        int page,
        int pageSize,
        string? search,
        string? sortBy,
        bool desc,
        CancellationToken ct
    )
    {
        var query = db.Plans.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(s)); 
        }
        if (!string.IsNullOrWhiteSpace(sortBy))
        {
            query = sortBy.ToLower() switch
            {
                "createdAt" => desc? query.OrderByDescending(f=> f.CreatedAt) : query.OrderBy(f => f.CreatedAt),
                "periodStart" => desc? query.OrderByDescending(f=> f.PeriodStart) : query.OrderBy(f => f.PeriodStart),
                "periodEnd" => desc? query.OrderByDescending(f=> f.PeriodEnd) : query.OrderBy(f => f.PeriodEnd),
                "name" => desc? query.OrderByDescending(f=> f.Name) : query.OrderBy(f => f.Name),

                _ => query.OrderBy(f=> f.Name)
            };
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((page-1)*pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, totalCount);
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