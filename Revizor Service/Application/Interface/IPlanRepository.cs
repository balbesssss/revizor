using Revizor_Service.Domain.Entity;

namespace Revizor_Service.Application.Interface;

public interface IPlanRepoitory
{
    void DeleteAsync(Plan plan);
    Task<Plan?> GetCurrentPlan(CancellationToken ct);
    Task<Plan?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(Plan plan, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
    Task<(List<Plan>, int)> GetAllAsync(int page, int pageSize, string? search, string? sotrBy, bool desc, CancellationToken ct);
}