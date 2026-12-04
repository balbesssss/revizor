using Revizor_Service.Application.Response;
using Revizor_Service.Domain.Entity;

namespace Revizor_Service.Application.Interface;

public interface IPlanAssigmentRepoitory
{
    Task<List<PlanAssigment>> GetAllByPlanAsync(Guid planId, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
    Task<PlanAssigment?> GetByAssigmentIdAndTargetUserAsync(Guid assigmentId, Guid targetUserId, CancellationToken ct);
    Task AddRangeAsync(List<PlanAssigment> planAssigments, CancellationToken ct);
    Task<List<DataPlanOfAssigment>> GetByPlanIdAsync(Guid planId, CancellationToken ct);
}
