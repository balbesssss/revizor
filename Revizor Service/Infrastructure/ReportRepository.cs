using Microsoft.EntityFrameworkCore;
using Revizor_Service.Application.Interface;
using Revizor_Service.Database;
using Revizor_Service.Domain.Entity;
using Revizor_Service.Application.Response;

namespace Revizor_Service.Infrastructure;

public class ReportRepository(AppDbContext db) : IReportRepoitory
{
    public async Task AddAsync(Report report, CancellationToken ct)
    {
        await db.Reports.AddAsync(report,ct);
    }

    public Task<List<DataReportToFront>> GetAllAsync(CancellationToken ct)
    {
        var results = db.Reports
                .AsNoTracking()
                .Select(p=> new DataReportToFront {
                    Id = p.Id,
                    PlanId = p.Plan!.Id,
                    Name = p.Plan.Name,
                    PeriodStart = p.Plan.PeriodStart,
                    PeriodEnd = (DateOnly)p.Plan.PeriodEnd!,
                    }).ToListAsync(ct);
        return results;
    }

    public Task<List<DataReportToFront>> GetMyAsync(Guid userId, CancellationToken ct)
    {
                var results = db.Reports
                .AsNoTracking()
                .Where(r=> r.UserId == userId)
                .Select(p=> new DataReportToFront {
                    Id = p.Id,
                    PlanId = p.Plan!.Id,
                    Name = p.Plan.Name,
                    PeriodStart = p.Plan.PeriodStart,
                    PeriodEnd = (DateOnly)p.Plan.PeriodEnd!,
                    }).ToListAsync(ct);
        return results; 
    }

    public Task<Report?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return db.Reports.Include(r=> r.Plan).FirstOrDefaultAsync(p=> p.Id == id, ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await db.SaveChangesAsync(ct);
    }

    public async Task<Dictionary<string, List<RecordItem>>> GetReportsByPlan(Guid planId, CancellationToken ct)
    {
        var plan = await db.Plans.FirstOrDefaultAsync(p=> p.Id == planId,ct);
        if (plan == null) return [];

        var assignments = await db.PlanAssigments
            .Where(a => a.PlanId == planId)
            .Include(a => a.PassBy)
            .Include(a => a.Facility)
            .ToListAsync(ct);

        var records = await db.Records
            .Where(r => r.PlanAssigment.PlanId == planId)
            .Include(r=> r.PlanAssigment)
            .ToListAsync(ct);

        var result = assignments
            .Where(a => records.Any(r => r.PlanAssigmentId == a.Id))
            .GroupBy(a => a.PassBy)
            .Select(g => new DataReportWithRecords
            {
                Id = g.Key!.Id,
                FullName = g.Key.GetFullName(),
                Resords = g.Select(a =>
                {
                    var record = records.FirstOrDefault(r => r.PlanAssigmentId == a.Id);
                    return new RecordItem
                    {
                        FacilityTitle = a.Facility!.Title,
                        FacilityLocation = a.Facility.Location,
                        StartAt = record != null 
                            ? TimeOnly.FromDateTime(record.PlanAssigment.PassAt) 
                            : TimeOnly.MinValue,
                        EndAt = record?.EndAt ?? TimeOnly.MinValue,
                        PassegeWay = record?.PassageWay ?? 0f
                    };
                }).ToList()
            })
            .ToDictionary(p=> p.FullName, p=> p.Resords);
        return result;
    }
}
