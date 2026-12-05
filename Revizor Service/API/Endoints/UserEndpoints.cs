using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Revizor_Service.API.Contracts;
using Revizor_Service.Application.Command.Create;
using Revizor_Service.Application.Command.Update;
using Revizor_Service.Application.Handler;
using Revizor_Service.Domain.Entity;
using Revizor_Service.Responses;
using Revizor_Service.Services;

namespace Revizor_Service.API.Endoints;

public static class UserEndpoints
{
    public static IEndpointRouteBuilder UserBuiderEndpoints (this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/users")
            .WithTags("User")
            .RequireAuthorization("admin");

        group.MapGet("/", async (UserHandler handler, CancellationToken ct) => 
        {
            var users = await handler.GetAllAsync(ct);
            return Results.Ok(ApiResponses<IEnumerable<UserResponse>>.Ok(users));
        });

        group.MapPost("/", async (UserHandler handler, CreateUserCommand dto, CancellationToken ct) =>
        {
            var userId = await handler.CreateAsync(dto,ct);
            return Results.Created($"/users/{userId}", ApiResponses.Ok("User is created"));
        });

        group.MapPost("/{userId}/archive", async (UserHandler handler, Guid userId, CancellationToken ct) =>
        {
            await handler.ArchiveUser(userId,ct);
            return Results.NoContent();
        });

        group.MapDelete("/{userId}", async (UserHandler handler, Guid userId, CancellationToken ct) =>
        {
            await handler.DeleteAsync(userId,ct);
            return Results.NoContent();
        });

        group.MapGet("/{userId}", async (UserHandler handler, Guid userId, CancellationToken ct) =>
        {
            var user = await handler.GetUserResponseById(userId, ct);
            return user != null ? 
            Results.Ok(ApiResponses<UserResponse>.Ok(user)) : Results.NotFound(ApiResponses.Fail("User does not exists", ExceptionCode.DoesNotExists));
        });

        group.MapPatch("/{userId}",async (UserHandler handler, Guid userId, UserUpdate dto, CancellationToken ct ) =>
        {
            await handler.UpdateAsync(userId,dto,ct);
            return Results.NoContent();
        });
        
        return app;
    }
}
