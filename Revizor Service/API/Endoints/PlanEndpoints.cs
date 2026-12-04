using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Revizor_Service.API.Contracts;
using Revizor_Service.API.Extension;
using Revizor_Service.Application.Command.Create;
using Revizor_Service.Application.Command.Update;
using Revizor_Service.Application.Handler;
using Revizor_Service.Domain.Entity;
using Revizor_Service.Responses;
using Revizor_Service.Services;

namespace Revizor_Service.API.Endoints;

public static class PlanEndpoints
{
    public static IEndpointRouteBuilder PlanBuilderEndpoint ( this IEndpointRouteBuilder app )
    {
        var group = app.MapGroup("/plan")
            .WithTags("Plan");

        group.MapGet("/", async (PlanHandler handler, CancellationToken ct) => 
        {
            var res = await handler.GetAllASync(ct);
            return Results.Ok(ApiResponses<IEnumerable<Plan>>.Ok(res));
        })
        .RequireAuthorization("admin");

        group.MapGet("/{planId}", async (PlanHandler handler, Guid planId, CancellationToken ct) =>
        {
            var plan = await handler.GetByIdAsync(planId, ct);
            return Results.Ok(ApiResponses<Plan>.Ok(plan));
        })
        .RequireAuthorization("admin");

        group.MapPost("/", async (PlanHandler handler, CreatePlanCommand dto, CancellationToken ct) =>
        {
            await handler.CreateAsync(dto, ct);
            return Results.Created("/plan/",ApiResponses.Ok("Plan is created"));    
        })
        .RequireAuthorization("admin");

        group.MapPatch("/{planId}",async (PlanHandler handler, Guid planId, ClaimsPrincipal claims, PlanUpdate dto, CancellationToken ct ) =>
        {
            await handler.UpdateAsync(planId,dto,ct);
            return Results.NoContent();

        })
        .RequireAuthorization("admin");

        group.MapDelete("/{planId}", async (PlanHandler handler, Guid planId, CancellationToken ct) =>
        {
            await handler.DeleteAsync(planId, ct);
            return Results.NoContent();     
        })
        .RequireAuthorization("admin");

        group.MapGet("/current", async (PlanHandler handler, ClaimsPrincipal claims, CancellationToken ct ) =>
        {
            var currentPlan = await db.Plans.AsNoTracking().FirstOrDefaultAsync(p=>p.IsArchived==false, ct);
            if (currentPlan == null) return Results.Ok(ApiResponses.Ok("current plan is empty"));

            var userId = claims.UserFromClaims();
            var role = claims.FindFirstValue(ClaimTypes.Role);

            if (role == "admin")
            {
                var assigments = await db.PlanAssigments
                    .AsNoTracking()
                    .Where(r=> r.PlanId == currentPlan.Id)
                    .Include(r=> r.Facility)
                    .Include(r=> r.PassBy)
                    .Include(r=> r.ResponsiblePerson)
                    .ToListAsync(ct);
                var results = assigments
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
                                .FirstOrDefault()
                        };
                    })
                    .ToList();
                return Results.Ok(ApiResponses<DataCurrentPlanOfAssigment>.Ok(new () {NamePlan = currentPlan.Name, Assigments=results}));
            }
            if (role == "revizor")
            {
                var assigments = await db.PlanAssigments
                    .AsNoTracking()
                    .Where(r=> r.PlanId == currentPlan.Id)
                    .Where(r=> r.PassById == userId)
                    .Include(r=> r.Facility)
                    .Include(r=> r.PassBy)
                    .Include(r=> r.ResponsiblePerson)
                    .ToListAsync(ct);
                return Results.Ok(ApiResponses<List<PlanAssigment>>.Ok(assigments));
            }
            else {return Results.BadRequest();}

        })
        .RequireAuthorization(policy => policy.RequireRole("admin","revizor"));

        group.MapPost("/archived", async (PlanHandler handler, CancellationToken ct) =>
        {
            var plan = await db.Plans.FirstOrDefaultAsync(p=> p.IsArchived == false, ct);
            if (plan == null) return Results.NotFound(ApiResponses.Fail("plan not found",ExceptionCode.NotFound));
            plan.Archived();
            await db.SaveChangesAsync(ct);
            return Results.NoContent();
        })
        .RequireAuthorization("admin");

        return app;
    }
}
