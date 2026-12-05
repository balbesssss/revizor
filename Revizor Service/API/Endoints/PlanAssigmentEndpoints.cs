using System.Security.Claims;
using Revizor_Service.API.Contracts;
using Revizor_Service.Application.Command.Create;
using Revizor_Service.Application.Handler;
using Revizor_Service.Domain.Entity;

namespace Revizor_Service.API.Endoints;

public static class PlanAssigmentEndpoints
{
    public static IEndpointRouteBuilder PlanAssigmentBuilderEndpoint (this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/plan-assigment")
            .WithTags("PlanAssigment")
            .RequireAuthorization("admin");

        group.MapGet("/{planId}" , async (PlanAssigmentHandler handler, Guid planId, CancellationToken ct) =>
        {
            var result = await handler.GetAssigmentsByPlanId(planId, ct);
            return Results.Ok(ApiResponses<List<PlanAssigment>>.Ok(result)) ;
        });

        group.MapPost("/{planId}", async (
            PlanAssigmentHandler handler, 
            ClaimsPrincipal claims, 
            Guid planId, 
            List<CreatePlanAssigmentCommand> dtos, 
            CancellationToken ct) =>
        {
            await handler.AddAsync(planId, dtos, ct);
            return Results.Ok(ApiResponses.Ok("Plan Assigments created")); 
        });

        return app;
    }
}
