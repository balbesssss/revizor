using Revizor_Service.Application.Interface;
using Revizor_Service.Domain.Entity;
using Revizor_Service.Application.Response;
using Revizor_Service.Application.Command.Report;

namespace Revizor_Service.Application.Handler;

public class ReportHandler(
    IReportRepoitory repo, 
    IUserRepository userRepository, 
    ICurrentUserService currentUser,
    IReportService reportService
)
{
    public async Task GenerateReport(Guid planId, CancellationToken ct)
    {
        var isAdmin = currentUser.IsAdmin;
        var user = await userRepository.GetByIdAsync(currentUser.UserId,ct) ?? throw new UnauthorizedAccessException();
        var userReport = new UserReport(user.Id, user.GetFullNameForFileName(), user.GetFullName());
        if (isAdmin)
        {
            var success = await reportService.CreateDocumentReportAdmin(planId, userReport, ct);
            if (success == 0) return;
            return; 
        }
        else
        {
            var success = await reportService.CreateDocumentReportRevizor(planId, userReport, ct);
            if (success == 0) return;
            return;
        }
    }

    public async Task<List<DataReportToFront>> GetAllAsync(CancellationToken ct)
    {
        return await repo.GetAllAsync(ct);
    }

    public async Task<List<DataReportToFront>> GetMyAsync(CancellationToken ct)
    {
        return await repo.GetMyAsync(currentUser.UserId, ct);
    }

    public async Task<Dictionary<string, List<RecordItem>>> GetReportsByPlan(Guid planId, CancellationToken ct)
    {
        return await repo.GetReportsByPlan(planId, ct);
    }

    public async Task<Report?> GetByIdAsync(Guid id,CancellationToken ct)
    {
        var report = await repo.GetByIdAsync(id, ct);
        return report;
    }
}
