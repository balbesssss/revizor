using Revizor_Service.Application.Command.Create;
using Revizor_Service.Application.Handler;
using Revizor_Service.API.Contracts;
using Revizor_Service.Domain.Entity;
using Revizor_Service.Application.Command.Update;
using Revizor_Service.Application.Response;

namespace Revizor_Service.API.Endoints;

public static class FacilityEndpoints
{
    public static IEndpointRouteBuilder FacilityBuilderEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("facility")
            .WithTags("Facility")
            .RequireAuthorization("admin");

        group.MapGet("/", async 
        (
            CancellationToken ct,
            FacilityHandler handler, 
            bool desc = false,
            int page = 1,
            int pageSize = 10,
            string? search = null,
            string? sortBy = null
        ) =>
        {
            var res = await handler.GetPagedResultsAsync(page,pageSize, search, sortBy, desc,ct);
            return Results.Ok(ApiResponses<PagedResults<Facility>>.Ok(res));
        });

        group.MapPost("/", async (FacilityHandler handler, CreateFacilityCommand dto, CancellationToken ct) =>
        {
            await handler.CreateAsync(dto, ct);
            return Results.Created("/facilities/", ApiResponses.Ok("Facility is created"));
        });

        group.MapDelete("/{facilityId}", async (FacilityHandler handler, Guid facilityId, CancellationToken ct) =>
        {
            await handler.DeleteAsync(facilityId, ct);
            return Results.NoContent();
        });

        group.MapGet("/{facilityId}", async (FacilityHandler handler, Guid facilityId, CancellationToken ct) =>
        {
            var facility = await handler.GetByIdAsync(facilityId, ct);
            if (facility == null) return Results.NotFound(ApiResponses.Fail("facility not found", ExceptionCode.NotFound));
            return Results.Ok(ApiResponses<Facility>.Ok(data: facility));
        });

        group.MapPatch("/{facilityId}", async (FacilityHandler handler, Guid facilityId, FacilityUpdate dto, CancellationToken ct) =>
        {
            var facility = handler.UpdateAsync(facilityId, dto, ct);
            return Results.NoContent();
        });

        return app;
    }
}
