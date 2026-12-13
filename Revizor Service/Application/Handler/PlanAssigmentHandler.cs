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
        var (id,plan, assigment) = await repoAssigment.GetAssigmentByCurrentPlan(revizorId, ct);
        var results = assigment
            .GroupBy(a => a.FacilityId)
            .Select(g =>
            {
                var first = g.First();
                return new AssigmentItem
                {
                    Id = first.Id,
                    FacilityId = g.Key,
                    FacilityTitle = first.Facility!.Title,
                    FacilityLocation = first.Facility!.Location,
                    PassAt = g.Select(u => u.PassAt).FirstOrDefault(),
                    Revizors = g.Select(u => new UserShort
                    {
                        Id = u.PassById,
                        FullName = u.PassBy!.GetFullName()
                    }).ToList(),
                    ResponsiblePerson = g
                        .Where(r => r.ResponsiblePersonId != null && r.ResponsiblePerson != null)
                        .Select(r => new UserShort
                        {
                            Id = r.ResponsiblePersonId!.Value,
                            FullName = r.ResponsiblePerson!.GetFullName()
                        })
                        .FirstOrDefault(),
                    IsDone = g.Select(p=> p.IsDone).First()
                };
            })
            .ToList();
        return new() {PlanId = id, NamePlan = plan, Assigments = results };
    }
    public async Task AddAsync(Guid planId, List<CreatePlanAssigmentCommand> dtos, CancellationToken ct)
    {
        var plan = await repoPlan.GetByIdAsync(planId, ct);
        if (plan == null) return;

        if (dtos.Count == 0) return;

        var assigments = dtos.Select(dto => new PlanAssigment(planId, dto.FacilityId, dto.PassAt, dto.PassById, dto.ResponsiblePersonId)).ToList();
        await repoAssigment.AddRangeAsync(assigments, ct);
        await repoAssigment.SaveChangesAsync(ct);
    }

    public async Task<PagedResults<DataPlanOfAssigment>> GetAssigmentsByPlanId
    (
        Guid planId, 
        CancellationToken ct,
        int page,
        int pageSize
    )
    {
        var (items, totalCount) = await repoAssigment.GetAllByPlanAsync(planId,ct,page,pageSize);

        return new() 
        {
            Items = items, 
            Page = page, 
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount/(double)pageSize),
            HasNextPage = page * pageSize < totalCount,
            HasPreviousPage = page > 1
        };   
    }
}