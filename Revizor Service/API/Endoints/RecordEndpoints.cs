using Revizor_Service.API.Contracts;
using Revizor_Service.Application.Command.Create;
using Revizor_Service.Application.Command.Update;
using Revizor_Service.Application.Handler;

namespace Revizor_Service.API.Endoints;

public static class RecordEndpoints
{
    public static IEndpointRouteBuilder RecordBuilderEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/record")
            .WithTags("Record");

        group.MapPost("/", async (RecordHandler handler, CreateRecordCommand dto, CancellationToken ct) =>
        {
            var record = await handler.CreateAsync(dto, ct);
            return Results.Created($"/record/{record}", ApiResponses.Ok("record add"));
        })
        .RequireAuthorization(p => p.RequireRole("admin", "revizor"));

        group.MapPatch("/{recordId}", async (RecordHandler handler, Guid recordId, RecordUpdate dto, CancellationToken ct) =>
        {
            await handler.UpdateAsync(recordId, dto, ct);
            return Results.NoContent();
        });

        group.MapGet("/{assigmentId}", async (RecordHandler handler, Guid assigmentId, CancellationToken ct) =>
        {
            return await handler.GetByIdASync(assigmentId, ct);
        });
 
        return app;
    }
}
