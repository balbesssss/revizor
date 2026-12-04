using Revizor_Service.Domain.Entity;

namespace Revizor_Service.Application.Interface;

public interface IRecordRepoitory
{
    Task<List<Record>> GetRecordsByPlan (Guid planId, CancellationToken ct);
    Task<bool> ExistRecordByAssigmentId(Guid assigmentId, CancellationToken ct);
    Task<Record?> GetByIdAsync(Guid recordId, CancellationToken ct);
    Task AddAsync(Record record, CancellationToken ct);
    Task SaveChangesAsync (CancellationToken ct);
}
