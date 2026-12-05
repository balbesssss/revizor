using System.Text;
using System.Text.Json;
using Revizor_Service.API.Contracts;
using Revizor_Service.API.Extension;
using Revizor_Service.Application.Command.Security;
using Revizor_Service.Application.Handler;
using Revizor_Service.Application.Responses;

namespace Revizor_Service.API.Endoints;

public static class SecurityEndpoints
{
    public static IEndpointRouteBuilder ServiceBuilderEndpoints (this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/service")
            .WithTags("Service");
            
        group.MapPost("/login", async (SecurityHandler securityHandler, HttpContext httpContext, LoginCommand dto, CancellationToken ct) =>
        {
            var authData = await securityHandler.Login(dto, ct);
            
            httpContext.AppendCookiesInfo("refreshToken", authData.RefreshToken, authData.RefreshExpireTime);

            return Results.Ok(
                ApiResponses<Token>.Ok(new Token() {AccessToken = authData.AccessToken}));
        });

        group.MapPost("/refresh", async (SecurityHandler securityHandler, HttpContext httpContext, CancellationToken ct) =>
        {
            var refreshToken = httpContext.Request.Cookies["refreshToken"];
            if (refreshToken == null) return Results.Unauthorized();
            
            var authData = await securityHandler.Refresh(refreshToken, ct);
            
            httpContext.AppendCookiesInfo("refreshToken", authData!.RefreshToken, authData.RefreshExpireTime);

            return Results.Ok(
                ApiResponses<Token>.Ok(new Token() {AccessToken = authData.AccessToken}));
        });

        group.MapGet("/users/me", async (SecurityHandler securityHandler, HttpContext http, CancellationToken ct) =>
        {
            var currentUser = await securityHandler.GetInfoOfCurrentUser(ct);

            var json = JsonSerializer.Serialize(currentUser);
            var base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(json));

            http.AppendCookiesInfo("userInfo", base64, DateTime.Now.AddDays(7));

            return Results.NoContent();
        })
        .RequireAuthorization(policy => policy.RequireRole("admin","revizor"));

        group.MapPost("/users/me/change-password/", async (SecurityHandler securityHandler, string password, CancellationToken ct) =>
        {   
            await securityHandler.SetPassword(password, ct);
            return Results.NoContent();
        })
        .RequireAuthorization(policy => policy.RequireRole("admin","revizor"));
        
        return app;
    }
}
