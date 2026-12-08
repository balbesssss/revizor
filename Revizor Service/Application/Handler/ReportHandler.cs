using Revizor_Service.Application.Interface;
using Revizor_Service.Domain.Entity;
using Revizor_Service.Application.Response;

namespace Revizor_Service.Application.Handler;

public class ReportHandler(
    IReportRepoitory repo,
    IUserRepository userRepository,
    ICurrentUserService currentUser,
    IReportService reportService,
    IReportRepoitory reportRepoitory
)
{
    public async Task GenerateReport(Guid planId, CancellationToken ct)
    {
        var recordsByUser = await reportRepoitory.GetRecordsByPlan(planId, ct);
        string filepath;

        if (currentUser.IsAdmin)
            filepath = reportService.CreateDocumentReportAdmin(recordsByUser, DateTime.Now);

        else
        {
            var user = await userRepository.GetByIdAsync(currentUser.UserId, ct) ?? throw new UnauthorizedAccessException("user not authorizated");
            filepath = reportService.CreateDocumentReportRevizor(user.GetInitialsFullName(), recordsByUser[user.GetFullName()], DateTime.Now);
        }
        await repo.AddAsync(new Report(currentUser.UserId, planId, filepath), ct);
        await repo.SaveChangesAsync(ct);
    }

    public Task<Dictionary<string, List<RecordItem>>> GetRecordsByPlan(Guid plaId, CancellationToken ct)
    {
        return reportRepoitory.GetRecordsByPlan(plaId, ct);
    }

    public async Task<PagedResults<DataReportToFront>> GetAllAsync(
        int page,
        int pageSize,
        string? search,
        string? sortBy,
        bool desc,
        CancellationToken ct)
    {
        Guid? userId = currentUser.Role == "admin" ? null : currentUser.UserId;

        return await repo.GetAllAsync(userId, page, pageSize, search, sortBy, desc, ct);
    }

    public Task<Report?> GetByIdAsync(Guid id, CancellationToken ct) =>
        repo.GetByIdAsync(id, ct);
}