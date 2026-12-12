using Revizor_Service.API.Contracts;
using Revizor_Service.Application.Command.Create;
using Revizor_Service.Application.Handler;
using Revizor_Service.Application.Interface;
using Revizor_Service.Application.Response;

namespace Revizor_Service.API.Endoints;

public static class PlanAssigmentEndpoints
{
    public static IEndpointRouteBuilder PlanAssigmentBuilderEndpoint(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/plan-assigment")
            .WithTags("PlanAssigment");

        group.MapGet("/{planId}", async 
        (
            PlanAssigmentHandler handler, 
            Guid planId, 
            CancellationToken ct,
            int page = 1,
            int pageSize = 10
        ) =>
        {
            var result = await handler.GetAssigmentsByPlanId(planId, ct,page,pageSize);

            return Results.Ok(ApiResponses<PagedResults<DataPlanOfAssigment>>.Ok(result));
        })
        .RequireAuthorization("admin");

        group.MapPost("/{planId}", async (
            PlanAssigmentHandler handler,
            Guid planId,
            List<CreatePlanAssigmentCommand> dtos,
            CancellationToken ct) =>
        {
            await handler.AddAsync(planId, dtos, ct);
            return Results.Created("", ApiResponses.Ok("Plan Assigments created"));
        })
        .RequireAuthorization(p=> p.RequireRole("admin", "revizor"));

        group.MapGet("/current", async (
            PlanAssigmentHandler handler,
            IPlanExportService service,
            CancellationToken ct,
            string? format) =>
        {
            var data = await handler.GetAssigmentByCurrentPlan(ct);
            if (format != null)
            {
                var file = service.ExportAssigments(data, format);
                return Results.File(file.Content, file.ContentType, file.FileName);
            }
            return Results.Ok(ApiResponses<DataCurrentPlanOfAssigment>.Ok(data));
        })
        .RequireAuthorization(p=> p.RequireRole("admin", "revizor"));

        return app;
    }
}
