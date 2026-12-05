using Revizor_Service.Application.Command.Create;
using Revizor_Service.Application.Interface;
using Revizor_Service.Application.Response;
using Revizor_Service.Domain.Entity;

namespace Revizor_Service.Application.Handler;

public class PlanAssigmentHandler(
    IPlanAssigmentRepoitory repoAssigment,
    IPlanRepoitory repoPlan,
    ICurrentUserService currentUserService
)
{
    public async Task<DataCurrentPlanOfAssigment> GetAssigmentByCurrentPlan(CancellationToken ct)
    {
        Guid? revizorId = currentUserService.IsAdmin ? null : currentUserService.UserId;
        return await 
    } 
    public async Task AddAsync(Guid id, List<CreatePlanAssigmentCommand> dtos, CancellationToken ct)
    {
        var plan = await repoPlan.GetByIdAsync(id, ct);
        if (plan == null) return;

        if (dtos.Count == 0) return;

        var assigments = dtos.Select(dto=> new PlanAssigment(plan.Id, dto.FacilityId,dto.PassAt, dto.PassById, dto.ResponsiblePersonId)).ToList();
        await repoAssigment.AddRangeAsync(assigments,ct);
        await repoAssigment.SaveChangesAsync(ct);
    }

    public async Task<List<DataPlanOfAssigment>> GetAssignmentsByPlanIdAsync(Guid planId, CancellationToken ct)
    {
        var assigments = await repoAssigment.GetByPlanIdAsync(planId, ct);
        return assigments;
    }

}