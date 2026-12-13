using Microsoft.EntityFrameworkCore;
using Revizor_Service.Application.Interface;
using Revizor_Service.Application.Response;
using Revizor_Service.Domain.Entity;

namespace Revizor_Service.Infrastructure.Database.Repository;

public class PlanAssignmentsRepository(AppDbContext db) : IPlanAssigmentRepoitory
{
    public async Task AddRangeAsync(List<PlanAssigment> planAssigments, CancellationToken ct)
    {
        await db.AddRangeAsync(planAssigments, ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await db.SaveChangesAsync(ct);
    }

    public async Task<(List<DataPlanOfAssigment>,int)> GetAllByPlanAsync
    (
        Guid planId, 
        CancellationToken ct,
        int page,
        int pageSize
    )
    {
        var query = db.PlanAssigments
                .AsNoTracking()
                .Where(p => p.PlanId == planId)
                .Include(p => p.PassBy)
                .Include(p => p.ResponsiblePerson)
                .Include(p => p.Facility);
        

        var quered = query.GroupBy(p => p.Facility)
                .Select(r => new DataPlanOfAssigment
                {
                    Facility = $"{r.Key.Title} {r.Key.Location}",
                    PassAt = r.Select(p => p.PassAt).FirstOrDefault(),
                    Revizors = r.Select(rev => new UserShort
                    {
                        Id = rev.PassById,
                        FullName = rev.PassBy!.GetFullName()
                    }).ToList(),
                    ResponsiblePerson = r
                        .Where(a => a.ResponsiblePersonId != null)
                        .Select(rp => new UserShort
                        {
                            Id = rp.ResponsiblePersonId!.Value,
                            FullName = rp.ResponsiblePerson!.GetFullName()
                        })
                        .FirstOrDefault()
                }); 

        var totalCount = await quered.CountAsync();

        var items = await quered
            .Skip((page-1)*pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
        return (items, totalCount);
    }

    public Task<PlanAssigment?> GetByAssigmentIdAndTargetUserAsync(Guid assigmentId, Guid targetUserId, CancellationToken ct) =>
        db.PlanAssigments.FirstOrDefaultAsync(p => p.Id == assigmentId && p.PassById == targetUserId, ct);

    public async Task<(Guid id, string plan, List<PlanAssigment> assigments)> GetAssigmentByCurrentPlan(Guid? revizorId, CancellationToken ct)
    {
        var currentPlan = await db.Plans
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.IsArchived == false, ct)
            ??
            throw new KeyNotFoundException("current plan not found");

        var query = db.PlanAssigments
            .AsNoTracking()
            .Where(r => r.PlanId == currentPlan.Id);

        if (revizorId.HasValue)
        {
            query = query.Where(r => r.PassById == revizorId.Value);
        }

        var assigments = await query
            .Include(r => r.Facility)
            .Include(r => r.PassBy)
            .Include(r => r.ResponsiblePerson)
            .ToListAsync(ct);

        return (currentPlan.Id, currentPlan.Name, assigments);
    }

    public async Task<Guid?> GetByIdAsync(Guid assigmentId, CancellationToken ct) =>
        await db.PlanAssigments.Where(p=> p.Id == assigmentId).Select(p=> p.Id).FirstOrDefaultAsync(ct);
}
