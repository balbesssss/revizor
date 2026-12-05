using Revizor_Service.API.Contracts;
using Revizor_Service.Application.Handler;
using Revizor_Service.Application.Response;
using Revizor_Service.Infrastructure.ReportXML;
using Revizor_Service.Services;

namespace Revizor_Service.API.Endoints;

public static class ReportEndpoints
{
    public static IEndpointRouteBuilder ReportBuilderEndpoints (this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/reports")
            .WithTags("Report");

        group.MapGet("/{planId}/generate", async (ReportHandler handler, Guid planId, CancellationToken ct) =>
        {
            await handler.GenerateReport(planId,ct);
            return Results.Ok(ApiResponses.Ok("report ready"));
        })
        .RequireAuthorization(p=> p.RequireRole("admin", "revizor"));

        group.MapGet("/", async (ReportHandler handler, CancellationToken ct) =>
        {
            var results = await handler.GetAllAsync(ct);
            return Results.Ok(ApiResponses<IEnumerable<DataReportToFront>>.Ok(results));
        })
        .RequireAuthorization(p=> p.RequireRole("admin"));

        group.MapGet("/my", async (ReportHandler handler, CancellationToken ct) =>
        {
            var results = await handler.GetMyAsync(ct);
            return Results.Ok(ApiResponses<IEnumerable<DataReportToFront>>.Ok(results));
        })
        .RequireAuthorization(p=> p.RequireRole("admin", "revizor"));

        group.MapGet("/{planId}" , async (ReportsServices reportsServices, Guid planId, CancellationToken ct) =>
        { 
            var result = await reportsServices.GetRecordsByPlan(planId, ct);
            return Results.Ok(ApiResponses<Dictionary<string, List<RecordItem>>>.Ok(result));
        })
        .RequireAuthorization("admin");

        group.MapGet("/{reportId}/download", async (ReportHandler handler, IConfiguration cfg, Guid reportId, CancellationToken ct) =>
        {
            var report = await handler.GetByIdAsync(reportId, ct);
            if (report==null) return Results.NotFound(
                                        ApiResponses.Fail(
                                        """
                                        report not found, try to generate report use next link '/planId/generate' . where planId - your necessary plan 
                                        """,
                                        ExceptionCode.NotFound));

            return Results.File(
                path: $"{cfg["folderReports"]}/Admin/{report.Plan!.PeriodStart.Month}_{report.Plan.PeriodStart.Year}.xlsx",
                contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileDownloadName: $"{report.Plan.PeriodStart.Month}_{report.Plan.PeriodStart.Year}.xlsx"
            );
        })
        .RequireAuthorization(p=> p.RequireRole("admin","revizor"));

        return app;
    }
}
