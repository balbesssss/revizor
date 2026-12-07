using Revizor_Service.API.Contracts;
using Revizor_Service.Application.Command.Create;
using Revizor_Service.Application.Command.Update;
using Revizor_Service.Application.Handler;
using Revizor_Service.Application.Response;
using Revizor_Service.Domain.Entity;

namespace Revizor_Service.API.Endoints;

public static class PlanEndpoints
{
    public static IEndpointRouteBuilder PlanBuilderEndpoint(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/plan")
            .WithTags("Plan");

        group.MapGet("/", async 
        (
            PlanHandler handler,
            CancellationToken ct,
            int page = 1,
            int pageSize = 10,
            string? search = null,
            string? sortBy = null,
            bool desc = false
        ) =>
        {
            var res = await handler.GetAllASync(ct, page, pageSize, search, sortBy, desc);
            return Results.Ok(ApiResponses<PagedResults<Plan>>.Ok(res));
        })
        .RequireAuthorization("admin");

        group.MapGet("/{planId}", async (PlanHandler handler, Guid planId, CancellationToken ct) =>
        {
            var plan = await handler.GetByIdAsync(planId, ct);
            if (plan == null) return Results.BadRequest("plan not found");
            return Results.Ok(ApiResponses<Plan>.Ok(plan));
        })
        .RequireAuthorization("admin");

        group.MapPost("/", async (PlanHandler handler, CreatePlanCommand dto, CancellationToken ct) =>
        {
            await handler.CreateAsync(dto, ct);
            return Results.Created("/plan/", ApiResponses.Ok("Plan is created"));
        })
        .RequireAuthorization("admin");

        group.MapPatch("/{planId}", async (PlanHandler handler, Guid planId, PlanUpdate dto, CancellationToken ct) =>
        {
            await handler.UpdateAsync(planId, dto, ct);
            return Results.NoContent();
        })
        .RequireAuthorization("admin");

        group.MapDelete("/{planId}", async (PlanHandler handler, Guid planId, CancellationToken ct) =>
        {
            await handler.DeleteAsync(planId, ct);
            return Results.NoContent();
        })
        .RequireAuthorization("admin");

        group.MapPost("/archived", async (PlanHandler handler, CancellationToken ct) =>
        {
            await handler.ArchiveAsync(ct);
            return Results.NoContent();
        })
        .RequireAuthorization("admin");

        group.MapPost("/unarchived/{planId}", async (Guid planId, PlanHandler handler, CancellationToken ct) =>
        {
            await handler.UnarchiveAsync(planId, ct);
            return Results.NoContent();
        })
        .RequireAuthorization("admin");

        return app;
    }
}
