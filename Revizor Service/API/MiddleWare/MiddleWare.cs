using Microsoft.AspNetCore.Diagnostics;
using Revizor_Service.API.Contracts;

namespace Revizor_Service.API.MiddleWare;

public static class MiddleWare
{
    public static void RegisterMiddleWare(this WebApplication AppBuilder)
    {
        var app = AppBuilder;
        app.UseExceptionHandler(errorApp =>
        {
            errorApp.Run(async context =>
            {
                var ex = context.Features.Get<IExceptionHandlerFeature>()?.Error;

                var (statusCode, message, code) = ErrorHandler.GetError(ex);

                context.Response.StatusCode = statusCode;
                await context.Response.WriteAsJsonAsync(ApiResponses.Fail(message, code));
            });
        });
        app.UseCors("AllowFrontend");
        app.UseSwagger();
        app.UseSwaggerUI();
        app.MapOpenApi();
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.Use(async (context, next) =>
        {
            if ((bool)context.User.Identity?.IsAuthenticated!)
            {
                var isActiveClaim = context.User.FindFirst("isActive")!.Value;

                if (!bool.TryParse(isActiveClaim, out var isActive) || !isActive)
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    await context.Response.WriteAsJsonAsync(ApiResponses.Fail("you blocked", ExceptionCode.Forbidden));
                    return;
                }
            }
            await next(context);
        });

    }
}
