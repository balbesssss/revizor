using Revizor_Service.API.Contracts;
using Revizor_Service.Application.Handler;
using Revizor_Service.Application.Response;

namespace Revizor_Service.API.Endoints;

public static class ReportEndpoints
{
    public static IEndpointRouteBuilder ReportBuilderEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/reports")
            .WithTags("Report");

        group.MapGet("/{planId}/generate", async (ReportHandler handler, Guid planId, CancellationToken ct) =>
        {
            await handler.GenerateReport(planId, ct);
            return Results.Ok(ApiResponses.Ok("report ready"));
        })
        .RequireAuthorization(p => p.RequireRole("admin", "revizor"));

        group.MapGet("/", async (
            ReportHandler handler, 
            CancellationToken ct,
            int page,
            int pageSize,
            string? search,
            string? sortBy,
            bool desc
            ) =>
        {
            var results = await handler.GetAllAsync(page,pageSize,search, sortBy, desc,ct);
            return Results.Ok(ApiResponses<PagedResults<DataReportToFront>>.Ok(results));
        })
        .RequireAuthorization(p => p.RequireRole("admin", "revizor"));

        group.MapGet("/{planId}", async (ReportHandler handler, Guid planId, CancellationToken ct) =>
        {
            var result = await handler.GetRecordsByPlan(planId, ct);
            return Results.Ok(ApiResponses<Dictionary<string, List<RecordItem>>>.Ok(result));
        })
        .RequireAuthorization("admin");

        group.MapGet("/{reportId}/download", async (
            ReportHandler handler,
            IConfiguration cfg,
            Guid reportId,
            CancellationToken ct
            ) =>
        {
            var report = await handler.GetByIdAsync(reportId, ct);
            if (report == null) return Results.NotFound(
                                        ApiResponses.Fail(
                                        """
                                        report not found, try to generate report use next link '/planId/generate' . where planId - your necessary plan 
                                        """,
                                        ExceptionCode.NotFound));

            return Results.File(
                path: $"{cfg["folderReports"]}/{report.FilePath}",
                contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileDownloadName: $"{report.Plan.PeriodStart.Month}_{report.Plan.PeriodStart.Year}.xlsx"
            );
        })
        .RequireAuthorization(p => p.RequireRole("admin", "revizor"));

        return app;
    }
}
