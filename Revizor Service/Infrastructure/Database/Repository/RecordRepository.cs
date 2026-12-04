using Microsoft.EntityFrameworkCore;
using Revizor_Service.Application.Interface;
using Revizor_Service.Domain.Entity;

namespace Revizor_Service.Infrastructure.Database.Repository;

public class RecordRepository(AppDbContext db) : IRecordRepoitory
{
    public Task<Record?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return db.Records.FirstOrDefaultAsync(r=>r.Id == id,ct);
    }

    public async Task AddAsync(Record record, CancellationToken ct)
    {
        await db.Records.AddAsync(record,ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await db.SaveChangesAsync(ct);
    }

    public Task<List<Record>> GetRecordsByPlan (Guid planId, CancellationToken ct)
    {
        return db.Records
            .Where(r => r.PlanAssigment.PlanId == planId)
            .Include(r=> r.PlanAssigment)
            .ToListAsync(ct);
    }

    public async Task<bool> ExistRecordByAssigmentId(Guid assigmentId, CancellationToken ct)
    {
        return await db.Records.FirstOrDefaultAsync(r=> r.PlanAssigmentId == assigmentId, ct) != null;  
    }
}
