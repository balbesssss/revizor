using Microsoft.EntityFrameworkCore;
using Revizor_Service.API.Contracts;
using Revizor_Service.Application.Command.Create;
using Revizor_Service.Application.DTO;
using Revizor_Service.Application.Handler;
using Revizor_Service.Domain.Entity;
using Revizor_Service.Services;

namespace Revizor_Service.Endoints;

public static class RoleEndpoints
{
    public static IEndpointRouteBuilder RoleBuilderEndoints (this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/roles")
            .WithTags("Role")
            .RequireAuthorization("admin");

        group.MapGet("/", async (RoleHandler handler, CancellationToken ct) => 
        {
            var res = await handler.GetAllAsync(ct);
            return Results.Ok(ApiResponses<IEnumerable<Role>>.Ok(res)); 
        });

        group.MapPost("/", async (RoleHandler handler, CreateRoleCommand dto, CancellationToken ct) =>
        {
            await handler.CreateAsync(dto.Name, ct);
            return Results.Ok(ApiResponses.Ok("Role is created"));
        });

        group.MapDelete("/{roleId}", async (RoleHandler handler, int roleId, CancellationToken ct) =>
        {
            await handler.DeleteAsync(roleId, ct);
            return Results.NoContent();
        });

        group.MapGet("/{roleId}", async (RoleHandler handler, int roleId, CancellationToken ct) =>
        {
            var role = await handler.GetByIdAsync(roleId, ct);
            return role != null ? Results.Ok(ApiResponses<Role>.Ok(data: role)) : Results.NotFound(ApiResponses.Fail("Role does not exists", ExceptionCode.DoesNotExists));
        });

        group.MapPatch("/{roleId}",async (RoleHandler handler, int roleId, RoleUpdate dto, CancellationToken ct) =>
        {
            await handler.UpdateAsync(roleId, dto.Name, ct);
            return Results.NoContent();
        });
        
        return app;
    }
}
