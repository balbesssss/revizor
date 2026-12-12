using Revizor_Service.Domain.Entity;
using Revizor_Service.Application.Response;

namespace Revizor_Service.Application.Interface;

public interface IReportRepoitory
{
    Task<Report?> ExistsReportsByUserAndPlan(Guid userId, Guid planId, CancellationToken ct);
    Task<Dictionary<string, List<RecordItem>>> GetRecordsByPlan(Guid planId, CancellationToken ct);
    Task<Report?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(Report report, CancellationToken ct);
    Task<PagedResults<DataReportToFront>> GetAllAsync
    (
        Guid? userId,
        int page,
        int pageSize,
        string? search,
        string? sortBy,
        bool desc,
        CancellationToken ct
    );
    Task SaveChangesAsync(CancellationToken ct);
}
