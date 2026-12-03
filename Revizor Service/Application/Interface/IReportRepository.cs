using Revizor_Service.Domain.Entity;
using Revizor_Service.Application.Response;

namespace Revizor_Service.Application.Interface;

public interface IReportRepoitory
{
    Task<Report?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(Report report, CancellationToken ct);
    Task<Dictionary<string, List<RecordItem>>> GetReportsByPlan(Guid planId, CancellationToken ct); 
    Task<List<DataReportToFront>> GetAllAsync(CancellationToken ct);
    Task<List<DataReportToFront>> GetMyAsync(Guid userId, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}
