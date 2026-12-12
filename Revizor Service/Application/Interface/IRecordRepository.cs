using Revizor_Service.Application.Response;
using Revizor_Service.Domain.Entity;

namespace Revizor_Service.Application.Interface;

public interface IRecordRepoitory
{
    Task <RecordResponse?> GetRecordByAssigment(Guid assigmentId, CancellationToken ct);
    Task<bool> ExistRecordByAssigmentId(Guid assigmentId, CancellationToken ct);
    Task<Record?> GetByIdAsync(Guid recordId, CancellationToken ct);
    Task AddAsync(Record record, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}
