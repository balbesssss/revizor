using Microsoft.EntityFrameworkCore;
using Revizor_Service.Application.Interface;
using Revizor_Service.Domain.Entity;
using Revizor_Service.Application.Response;

namespace Revizor_Service.Infrastructure.Database.Repository;

public class ReportRepository(AppDbContext db) : IReportRepoitory
{
    public async Task AddAsync(Report report, CancellationToken ct)
    {
        await db.Reports.AddAsync(report, ct);
    }

    public async Task<Dictionary<string, List<RecordItem>>> GetRecordsByPlan(Guid planId, CancellationToken ct)
    {
        var plan = await db.Plans.FirstOrDefaultAsync(p => p.Id == planId, ct);
        if (plan == null) return [];

        var assignments = await db.PlanAssigments
            .Where(a => a.PlanId == planId)
            .Include(a => a.PassBy)
            .Include(a => a.Facility)
            .ToListAsync(ct);

        var records = await db.Records
            .Where(r => r.PlanAssigment.PlanId == planId)
            .Include(r => r.PlanAssigment)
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
            .ToDictionary(p => p.FullName, p => p.Resords);
        return result;
    }

    public async Task<PagedResults<DataReportToFront>> GetAllAsync
    (
        Guid? userId,
        int page,
        int pageSize,
        string? search,
        string? sortBy,
        bool desc,
        CancellationToken ct
    ) 
    {
    var query = db.Reports.AsNoTracking();

        if (userId != null)
            query = query.Where(r => r.UserId == userId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(r => r.Plan!.Name.ToLower().Contains(s));
        }

        query = sortBy?.ToLower() switch
        {
            "name" => desc ? query.OrderByDescending(r => r.Plan!.Name) : query.OrderBy(r => r.Plan!.Name),
            "periodStart" => desc ? query.OrderByDescending(r => r.Plan!.PeriodStart) : query.OrderBy(r => r.Plan!.PeriodStart),
            "periodEnd" => desc ? query.OrderByDescending(r => r.Plan!.PeriodEnd) : query.OrderBy(r => r.Plan!.PeriodEnd),
            "createdAt" => desc ? query.OrderByDescending(r => r.CreatedAt) : query.OrderBy(r => r.CreatedAt),
            _ => query.OrderByDescending(r => r.CreatedAt)
        };

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new DataReportToFront
            {
                Id = p.Id,
                PlanId = p.Plan!.Id,
                Name = p.Plan.Name,
                PeriodStart = p.Plan.PeriodStart,
                PeriodEnd = (DateOnly)p.Plan.PeriodEnd!,
            })
            .ToListAsync(ct);

        return new ()
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
            HasNextPage = page * pageSize < totalCount,
            HasPreviousPage = page > 1
        };
    }
    public Task<Report?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return db.Reports.Include(r => r.Plan).FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await db.SaveChangesAsync(ct);
    }

    public Task<Report?> ExistsReportsByUserAndPlan(Guid userId, Guid planId, CancellationToken ct)
    {
        return db.Reports.FirstOrDefaultAsync(r=> r.UserId == userId && r.PlanId == planId, ct);
    }
}
