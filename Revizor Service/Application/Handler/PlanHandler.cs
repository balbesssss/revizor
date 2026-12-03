using Revizor_Service.Application.Command.Create;
using Revizor_Service.Application.Interface;
using Revizor_Service.Domain.Entity;
using Revizor_Service.DTO;

namespace Revizor_Service.Application.Handler;

public class PlanHandler(IPlanRepoitory repo)
{
    public async Task CreateAsync(CreatePlanCommand dto, CancellationToken ct)
    {
        var assigment = new Plan(dto.Name, dto.CreatedById, dto.PeriodStart, dto.PeriodEnd);
        await repo.AddAsync(assigment,ct);
        await repo.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Guid id, PatchPlan dto, CancellationToken ct)
    {
        var plan = await repo.GetByIdAsync(id, ct);
        if (plan == null) return;
        plan.Update(dto.Name, dto.PeriodEnd, dto.PeriodStart);
        await repo.SaveChangesAsync(ct);
    } 

    public async Task<Plan?> GetByIdAsync(Guid id,CancellationToken ct)
    {
        var plan = await repo.GetByIdAsync(id, ct);
        return plan;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var plan = await repo.GetByIdAsync(id,ct);
        if (plan == null) return;
        repo.DeleteAsync(plan);
        await repo.SaveChangesAsync(ct);
    } 
}
