using Revizor_Service.Application.Response;
using Revizor_Service.Domain.Entity;

namespace Revizor_Service.Application.Interface;

public interface IPlanAssigmentRepoitory
{
    Task<Guid?> GetByIdAsync(Guid assigmentId, CancellationToken ct);
    Task<(List<DataPlanOfAssigment>,int)> GetAllByPlanAsync
    (
        Guid planId, 
        CancellationToken ct,
        int page,
        int pageSize
    );
    Task SaveChangesAsync(CancellationToken ct);
    Task<(Guid id, string plan, List<PlanAssigment> assigments)> GetAssigmentByCurrentPlan(Guid? revizorId, CancellationToken ct);
    Task<PlanAssigment?> GetByAssigmentIdAndTargetUserAsync(Guid assigmentId, Guid targetUserId, CancellationToken ct);
    Task AddRangeAsync(List<PlanAssigment> planAssigments, CancellationToken ct);
}
