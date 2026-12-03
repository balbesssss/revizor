using Revizor_Service.Domain.Entity;
using Revizor_Service.Application.Response;

namespace Revizor_Service.Application.Interface;

public interface IReportRepoitory
{
    Task DeleteAsync(Guid Id, CancellationToken ct);
    Task<Report?> GetByIdAsync(Guid Id, CancellationToken ct);
    Task AddAsync(Report dto, CancellationToken ct);
    Task<Dictionary<string, List<RecordItem>>> GetReportsByPlan(Guid planId, CancellationToken ct); 
    Task<List<DataReportToFront>> GetAllAsync(CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}
