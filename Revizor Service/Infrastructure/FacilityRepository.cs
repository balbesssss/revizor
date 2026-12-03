using Microsoft.EntityFrameworkCore;
using Revizor_Service.Application.Interface;
using Revizor_Service.Database;
using Revizor_Service.Domain.Entity;

namespace Revizor_Service.Infrastructure;

public class FacilityRepository(AppDbContext db) : IFacilityRepository
{
    public async Task AddAsync(Facility facility, CancellationToken ct)
    {
        await db.Facilities.AddAsync(facility, ct);
    }

    public async Task SaveChangesAsync (CancellationToken ct)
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
        return db.Facilities.FirstOrDefaultAsync(f=> f.Id == id, ct);
    }
}