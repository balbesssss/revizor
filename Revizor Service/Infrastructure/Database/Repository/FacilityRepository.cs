using Microsoft.EntityFrameworkCore;
using Revizor_Service.Application.Interface;
using Revizor_Service.Application.Response;
using Revizor_Service.Domain.Entity;

namespace Revizor_Service.Infrastructure.Database.Repository;

public class FacilityRepository(AppDbContext db) : IFacilityRepository
{
    public async Task AddAsync(Facility facility, CancellationToken ct)
    {
        await db.Facilities.AddAsync(facility, ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await db.SaveChangesAsync(ct);
    }

    public void DeleteAsync(Facility facility)
    {
        db.Facilities.Remove(facility);
    }

    public Task<List<Facility>> GetAllAsync(CancellationToken ct)
    {
        return db.Facilities.AsNoTracking().ToListAsync(ct);
    }

    public Task<Facility?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return db.Facilities.FirstOrDefaultAsync(f => f.Id == id, ct);
    }

    public async Task<(List<Facility>, int)> GetPagedFacility
    (
        CancellationToken ct,
        int page,
        int pageSize,
        string? search,
        string? sortBy,
        bool desc
    )
    {
        var query = db.Facilities.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(f => 
                f.Title.ToLower().Contains(s) || 
                f.Location.ToLower().Contains(s));
        }
        if (!string.IsNullOrWhiteSpace(sortBy))
        {
            query = sortBy.ToLower() switch
            {
                "title" => desc? query.OrderByDescending(f=> f.Title) : query.OrderBy(f => f.Title),
                "location" => desc? query.OrderByDescending(f=> f.Location) : query.OrderBy(f => f.Location),
                _ => query.OrderBy(f=> f.Title)
            };
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((page-1)*pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }
}