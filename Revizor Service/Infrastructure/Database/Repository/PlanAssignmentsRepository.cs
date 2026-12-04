using Microsoft.EntityFrameworkCore;
using Revizor_Service.Application.Interface;
using Revizor_Service.Application.Response;
using Revizor_Service.Domain.Entity;

namespace Revizor_Service.Infrastructure.Database.Repository;

public class PlanAssignmentsRepository(AppDbContext db) : IPlanAssigmentRepoitory
{
    public Task<List<PlanAssigment>> GetAllByPlanAsync(Guid planId, CancellationToken ct)
    {
        return db.PlanAssigments
            .Where(p=> p.PlanId == planId)
            .Include(p=> p.Facility)
            .Include(p=>p.PassBy)
            .ToListAsync(ct);
    }
 
    public async Task AddRangeAsync(List<PlanAssigment> planAssigments, CancellationToken ct)
    {
        await db.AddRangeAsync(planAssigments, ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await db.SaveChangesAsync(ct);
    }

    public async Task<List<DataPlanOfAssigment>> GetByPlanIdAsync(Guid planId, CancellationToken ct)
    {
        var assigments = await db.PlanAssigments
                .AsNoTracking()
                .Where(p=> p.PlanId == planId)
                .Include(p=> p.PassBy)
                .Include(p=> p.ResponsiblePerson)
                .Include(p=> p.Facility)
                .ToArrayAsync(ct);

        var result = assigments.GroupBy(p=> p.Facility)
            .Select(r=> new DataPlanOfAssigment
            {
                Facility = $"{r.Key.Title} {r.Key.Location}",
                PassAt = r.Select(p=> p.PassAt).FirstOrDefault(),
                Revizors = r.Select(rev=> new UserShort
                {
                    Id = rev.PassById,
                    FullName = rev.PassBy!.GetFullName()
                }).ToList(),
                ResponsiblePerson = r
                    .Where(a => a.ResponsiblePersonId is not null)
                    .Select(rp=> new UserShort
                    {
                        Id = rp.ResponsiblePersonId!.Value,
                        FullName = rp.ResponsiblePerson!.GetFullName()
                    })
                    .FirstOrDefault()
            }).ToList();
        return result;
    }

    public Task<PlanAssigment?> GetByAssigmentIdAndTargetUserAsync(Guid assigmentId, Guid targetUserId, CancellationToken ct)
    {
        return db.PlanAssigments.FirstOrDefaultAsync(p=> p.Id == assigmentId && p.PassById == targetUserId, ct);
    }
}
