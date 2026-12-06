using Revizor_Service.Application.Command.Create;
using Revizor_Service.Application.Command.Update;
using Revizor_Service.Application.Interface;
using Revizor_Service.Domain.Entity;

namespace Revizor_Service.Application.Handler;

public class PlanHandler(
    IPlanRepoitory repo,
    ICurrentUserService currentUserService
    )
{
    public async Task CreateAsync(CreatePlanCommand dto, CancellationToken ct)
    {
        var assigment = new Plan(dto.Name.Trim(), currentUserService.UserId, dto.PeriodStart, dto.PeriodEnd);
        await repo.AddAsync(assigment, ct);
        await repo.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Guid id, PlanUpdate dto, CancellationToken ct)
    {
        var plan = await repo.GetByIdAsync(id, ct);
        if (plan == null) return;
        plan.Update(dto.Name, dto.PeriodEnd, dto.PeriodStart);
        await repo.SaveChangesAsync(ct);
    }

    public async Task ArchiveAsync(CancellationToken ct)
    {
        var plan = await repo.GetCurrentPlan(ct) ?? throw new KeyNotFoundException("plan not found");
        plan.Archived();
        await repo.SaveChangesAsync(ct);
    }

    public async Task UnarchiveAsync(Guid planId, CancellationToken ct)
    {
        var plan = await repo.GetByIdAsync(planId, ct) ?? throw new KeyNotFoundException("plan not found");
        plan.Unarchived();
        await repo.SaveChangesAsync(ct);
    }

    public Task<Plan?> GetCurrentPlan(CancellationToken ct)
    {
        return repo.GetCurrentPlan(ct);
    }

    public Task<List<Plan>> GetAllASync(CancellationToken ct)
    {
        return repo.GetAllAsync(ct);
    }

    public async Task<Plan?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var plan = await repo.GetByIdAsync(id, ct);
        return plan;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var plan = await repo.GetByIdAsync(id, ct);
        if (plan == null) return;
        repo.DeleteAsync(plan);
        await repo.SaveChangesAsync(ct);
    }
}
