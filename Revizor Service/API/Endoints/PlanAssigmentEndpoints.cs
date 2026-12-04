using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Revizor_Service.API.Contracts;
using Revizor_Service.API.Extension;
using Revizor_Service.Application.Command.Create;
using Revizor_Service.Application.Handler;
using Revizor_Service.Application.Response;
using Revizor_Service.Domain.Entity;
using Revizor_Service.Services;

namespace Revizor_Service.Endoints;

public static class PlanAssigmentEndpoints
{
    public static IEndpointRouteBuilder PlanAssigmentBuilderEndpoint (this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/plan-assigment")
            .WithTags("PlanAssigment")
            .RequireAuthorization("admin");

        group.MapGet("/{planId}" , async (PlanAssigmentHandler handler, Guid planId, CancellationToken ct) =>
        {
            var result = await handler.GetAssignmentsByPlanIdAsync(planId, ct);
            return Results.Ok(ApiResponses<IEnumerable<DataPlanOfAssigment>>.Ok(result)) ;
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
